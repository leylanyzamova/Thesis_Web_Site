using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RecipeShare.API.DTOs;
using RecipeShare.API.Services;
using System.Security.Claims;

namespace RecipeShare.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RecipesController : ControllerBase
{
    private readonly IRecipeService _svc;
    public RecipesController(IRecipeService svc) => _svc = svc;

    private int? CurrentUserId => User.Identity?.IsAuthenticated == true
        ? int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!)
        : null;

    /// <summary>Browse recipes — public, no login needed</summary>
    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<PagedResult<RecipeListDto>>> GetAll([FromQuery] RecipeQueryParams q)
        => Ok(await _svc.GetRecipesAsync(q, CurrentUserId));

    /// <summary>Get single recipe — public</summary>
    [HttpGet("{slug}")]
    [AllowAnonymous]
    public async Task<ActionResult<RecipeDetailDto>> GetBySlug(string slug)
    {
        var recipe = await _svc.GetRecipeBySlugAsync(slug, CurrentUserId);
        return recipe == null ? NotFound() : Ok(recipe);
    }

    /// <summary>Submit a new recipe — must be logged in. IsPublished is always forced to false; only admin can publish via /admin/recipes/{id}/review</summary>
    [HttpPost]
    [Authorize]
    public async Task<ActionResult<RecipeDetailDto>> Create([FromBody] CreateRecipeRequest req)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        // Force IsPublished=false — only admin approval can publish
        var safeReq = req with { IsPublished = false };
        var recipe = await _svc.CreateRecipeAsync(safeReq, userId);
        return CreatedAtAction(nameof(GetBySlug), new { slug = recipe.Slug }, recipe);
    }

    /// <summary>Update a recipe — owner only. Re-submits for admin review</summary>
    [HttpPut("{id:int}")]
    [Authorize]
    public async Task<ActionResult<RecipeDetailDto>> Update(int id, [FromBody] UpdateRecipeRequest req)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var recipe = await _svc.UpdateRecipeAsync(id, req, userId);
        return recipe == null ? NotFound() : Ok(recipe);
    }

    /// <summary>Delete — owner only</summary>
    [HttpDelete("{id:int}")]
    [Authorize]
    public async Task<IActionResult> Delete(int id)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        return await _svc.DeleteRecipeAsync(id, userId) ? NoContent() : NotFound();
    }

    /// <summary>Favorite toggle — must be logged in</summary>
    [HttpPost("{id:int}/favorite")]
    [Authorize]
    public async Task<ActionResult<object>> ToggleFavorite(int id)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var isFav = await _svc.ToggleFavoriteAsync(id, userId);
        return Ok(new { isFavorited = isFav });
    }

    /// <summary>Rate — must be logged in</summary>
    [HttpPost("{id:int}/rate")]
    [Authorize]
    public async Task<ActionResult<RatingResponse>> Rate(int id, [FromBody] RatingRequest req)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var result = await _svc.RateRecipeAsync(id, userId, req.Score);
        return result == null ? BadRequest(new { message = "Score must be between 1 and 5." }) : Ok(result);
    }

    /// <summary>Comment — must be logged in</summary>
    [HttpPost("{id:int}/comments")]
    [Authorize]
    public async Task<ActionResult<CommentDto>> AddComment(int id, [FromBody] CreateCommentRequest req)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var comment = await _svc.AddCommentAsync(id, userId, req.Content);
        return comment == null ? BadRequest() : Ok(comment);
    }

    /// <summary>Delete comment — owner only</summary>
    [HttpDelete("comments/{commentId:int}")]
    [Authorize]
    public async Task<IActionResult> DeleteComment(int commentId)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        return await _svc.DeleteCommentAsync(commentId, userId) ? NoContent() : NotFound();
    }

    /// <summary>Get recipes by user — public</summary>
    [HttpGet("user/{userId:int}")]
    [AllowAnonymous]
    public async Task<ActionResult<PagedResult<RecipeListDto>>> GetByUser(
        int userId, [FromQuery] int page = 1, [FromQuery] int pageSize = 12)
        => Ok(await _svc.GetUserRecipesAsync(userId, page, pageSize, CurrentUserId));

    /// <summary>Get my own recipes (including pending/rejected) — must be logged in</summary>
    [HttpGet("mine")]
    [Authorize]
    public async Task<ActionResult<PagedResult<RecipeListDto>>> GetMine(
        [FromQuery] int page = 1, [FromQuery] int pageSize = 12)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        return Ok(await _svc.GetMyRecipesAsync(userId, page, pageSize));
    }

    /// <summary>Get favorites — must be logged in</summary>
    [HttpGet("favorites")]
    [Authorize]
    public async Task<ActionResult<PagedResult<RecipeListDto>>> GetFavorites(
        [FromQuery] int page = 1, [FromQuery] int pageSize = 12)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        return Ok(await _svc.GetFavoriteRecipesAsync(userId, page, pageSize, userId));
    }
}