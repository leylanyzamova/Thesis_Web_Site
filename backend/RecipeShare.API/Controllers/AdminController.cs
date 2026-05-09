using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RecipeShare.API.Data;
using RecipeShare.API.DTOs;
using RecipeShare.API.Models;
using System.Security.Claims;

namespace RecipeShare.API.Controllers;

[ApiController]
[Route("api/admin")]
[Authorize]
public class AdminController : ControllerBase
{
    private readonly AppDbContext _db;
    public AdminController(AppDbContext db) => _db = db;

    private async Task<bool> IsAdminAsync()
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var user = await _db.Users.FindAsync(userId);
        return user?.IsAdmin == true;
    }

    /// <summary>Pending recipes queue</summary>
    [HttpGet("recipes/pending")]
    public async Task<ActionResult<PagedResult<AdminRecipeListDto>>> GetPending(
        [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        if (!await IsAdminAsync()) return Forbid();

        var query = _db.Recipes.Include(r => r.Author)
            .Where(r => r.ApprovalStatus == ApprovalStatus.Pending)
            .OrderBy(r => r.CreatedAt);

        var total = await query.CountAsync();
        var items = await query.Skip((page-1)*pageSize).Take(pageSize).ToListAsync();
        return Ok(ToPagedResult(items, total, page, pageSize));
    }

    /// <summary>All recipes with optional status filter</summary>
    [HttpGet("recipes")]
    public async Task<ActionResult<PagedResult<AdminRecipeListDto>>> GetAll(
        [FromQuery] string? status, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        if (!await IsAdminAsync()) return Forbid();

        var query = _db.Recipes.Include(r => r.Author).AsQueryable();
        if (!string.IsNullOrEmpty(status) && Enum.TryParse<ApprovalStatus>(status, true, out var s))
            query = query.Where(r => r.ApprovalStatus == s);
        query = query.OrderByDescending(r => r.CreatedAt);

        var total = await query.CountAsync();
        var items = await query.Skip((page-1)*pageSize).Take(pageSize).ToListAsync();
        return Ok(ToPagedResult(items, total, page, pageSize));
    }

    /// <summary>Approve or reject — only admin can publish a recipe</summary>
    [HttpPost("recipes/{id:int}/review")]
    public async Task<ActionResult> ReviewRecipe(int id, [FromBody] ReviewRecipeRequest req)
    {
        if (!await IsAdminAsync()) return Forbid();

        var recipe = await _db.Recipes.FindAsync(id);
        if (recipe == null) return NotFound();

        switch (req.Action.ToLower())
        {
            case "approve":
                recipe.ApprovalStatus = ApprovalStatus.Approved;
                recipe.IsPublished    = true;   // ← ONLY admin can set this to true
                recipe.AdminNote      = req.Note ?? "✅ Your recipe has been approved and is now live!";
                break;
            case "reject":
                recipe.ApprovalStatus = ApprovalStatus.Rejected;
                recipe.IsPublished    = false;
                recipe.AdminNote      = req.Note ?? "Your recipe was not approved. Please review and resubmit.";
                break;
            default:
                return BadRequest(new { message = "Action must be 'approve' or 'reject'." });
        }

        recipe.ReviewedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        return Ok(new {
            message  = $"Recipe '{recipe.Title}' {recipe.ApprovalStatus.ToString().ToLower()}d.",
            status   = recipe.ApprovalStatus.ToString(),
            note     = recipe.AdminNote
        });
    }

    /// <summary>All users list</summary>
    [HttpGet("users")]
    public async Task<ActionResult> GetUsers([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        if (!await IsAdminAsync()) return Forbid();

        var total = await _db.Users.CountAsync();
        var items = await _db.Users
            .OrderByDescending(u => u.CreatedAt)
            .Skip((page-1)*pageSize).Take(pageSize)
            .Select(u => new {
                u.Id, u.Username, u.Email, u.DisplayName, u.IsAdmin, u.CreatedAt,
                RecipeCount = _db.Recipes.Count(r => r.AuthorId == u.Id)
            }).ToListAsync();

        return Ok(new { items, total, page, pageSize });
    }

    /// <summary>Toggle admin role</summary>
    [HttpPost("users/{id:int}/toggle-admin")]
    public async Task<ActionResult> ToggleAdmin(int id)
    {
        if (!await IsAdminAsync()) return Forbid();
        var user = await _db.Users.FindAsync(id);
        if (user == null) return NotFound();
        user.IsAdmin = !user.IsAdmin;
        await _db.SaveChangesAsync();
        return Ok(new { message = $"{user.Username} is now {(user.IsAdmin ? "an admin" : "a regular user")}.", isAdmin = user.IsAdmin });
    }

    private static PagedResult<AdminRecipeListDto> ToPagedResult(
        List<Recipe> items, int total, int page, int pageSize) =>
        new(items.Select(r => new AdminRecipeListDto(
            r.Id, r.Title, r.Slug, r.ImageUrl, r.Difficulty,
            new UserSummaryDto(r.Author.Id, r.Author.Username, r.Author.DisplayName, r.Author.AvatarUrl),
            r.ApprovalStatus.ToString(), r.AdminNote, r.CreatedAt
        )).ToList(), total, page, pageSize, (int)Math.Ceiling(total/(double)pageSize));
}