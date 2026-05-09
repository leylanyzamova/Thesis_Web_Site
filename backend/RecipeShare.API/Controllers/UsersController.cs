using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RecipeShare.API.Data;
using RecipeShare.API.DTOs;
using RecipeShare.API.Models;
using System.Security.Claims;

namespace RecipeShare.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly AppDbContext _db;
    public UsersController(AppDbContext db) => _db = db;

    private int? CurrentUserId => User.Identity?.IsAuthenticated == true
        ? int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!)
        : null;

    /// <summary>Get user profile by username — public</summary>
    [HttpGet("{username}")]
    [AllowAnonymous]
    public async Task<ActionResult<UserProfileDto>> GetByUsername(string username)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Username == username);
        if (user == null) return NotFound(new { message = "User not found." });

        var recipeCount    = await _db.Recipes.CountAsync(r => r.AuthorId == user.Id && r.IsPublished);
        var followerCount  = await _db.Follows.CountAsync(f => f.FollowingId == user.Id);
        var followingCount = await _db.Follows.CountAsync(f => f.FollowerId == user.Id);

        bool isFollowing = false;
        if (CurrentUserId.HasValue && CurrentUserId.Value != user.Id)
        {
            isFollowing = await _db.Follows.AnyAsync(f =>
                f.FollowerId == CurrentUserId.Value && f.FollowingId == user.Id);
        }

        return Ok(new UserProfileDto(
            user.Id, user.Username, user.DisplayName, user.AvatarUrl, user.Bio,
            user.IsAdmin, recipeCount, followerCount, followingCount,
            isFollowing, user.CreatedAt));
    }

    /// <summary>Toggle follow/unfollow — must be logged in</summary>
    [HttpPost("{userId:int}/follow")]
    [Authorize]
    public async Task<ActionResult<object>> ToggleFollow(int userId)
    {
        var currentUserId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        if (currentUserId == userId)
            return BadRequest(new { message = "You cannot follow yourself." });

        var targetUser = await _db.Users.FindAsync(userId);
        if (targetUser == null) return NotFound(new { message = "User not found." });

        var existing = await _db.Follows.FirstOrDefaultAsync(f =>
            f.FollowerId == currentUserId && f.FollowingId == userId);

        bool isFollowing;
        if (existing != null)
        {
            _db.Follows.Remove(existing);
            isFollowing = false;
        }
        else
        {
            _db.Follows.Add(new Follow
            {
                FollowerId = currentUserId,
                FollowingId = userId,
                CreatedAt = DateTime.UtcNow
            });
            isFollowing = true;
        }

        await _db.SaveChangesAsync();

        var followerCount = await _db.Follows.CountAsync(f => f.FollowingId == userId);
        return Ok(new { isFollowing, followerCount });
    }
}

// Extended DTO that includes isFollowing (for the viewing user)
public record UserProfileDto(
    int Id, string Username, string? DisplayName, string? AvatarUrl, string? Bio,
    bool IsAdmin, int RecipeCount, int FollowerCount, int FollowingCount,
    bool IsFollowing, DateTime CreatedAt);
