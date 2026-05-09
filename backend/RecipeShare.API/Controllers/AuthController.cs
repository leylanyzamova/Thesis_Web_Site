using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RecipeShare.API.Data;
using RecipeShare.API.DTOs;
using RecipeShare.API.Models;
using RecipeShare.API.Services;
using System.Security.Claims;

namespace RecipeShare.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly ITokenService _tokenService;

    public AuthController(AppDbContext db, ITokenService tokenService)
    {
        _db = db;
        _tokenService = tokenService;
    }

    /// <summary>Register a new user</summary>
    [HttpPost("register")]
    public async Task<ActionResult<AuthResponse>> Register([FromBody] RegisterRequest req)
    {
        if (await _db.Users.AnyAsync(u => u.Email == req.Email))
            return BadRequest(new { message = "Email already in use." });

        if (await _db.Users.AnyAsync(u => u.Username == req.Username))
            return BadRequest(new { message = "Username already taken." });

        var user = new User
        {
            Username     = req.Username,
            Email        = req.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(req.Password),
            DisplayName  = req.DisplayName ?? req.Username,
            IsAdmin      = false
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        var token = _tokenService.GenerateToken(user);
        return Ok(new AuthResponse(token, ToUserDto(user, 0, 0, 0)));
    }

    /// <summary>Login with email & password</summary>
    [HttpPost("login")]
    public async Task<ActionResult<AuthResponse>> Login([FromBody] LoginRequest req)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == req.Email);
        if (user == null || !BCrypt.Net.BCrypt.Verify(req.Password, user.PasswordHash))
            return Unauthorized(new { message = "Invalid email or password." });

        var recipeCount    = await _db.Recipes.CountAsync(r => r.AuthorId == user.Id && r.IsPublished);
        var followerCount  = await _db.Follows.CountAsync(f => f.FollowingId == user.Id);
        var followingCount = await _db.Follows.CountAsync(f => f.FollowerId == user.Id);

        var token = _tokenService.GenerateToken(user);
        return Ok(new AuthResponse(token, ToUserDto(user, recipeCount, followerCount, followingCount)));
    }

    /// <summary>Get current authenticated user</summary>
    [HttpGet("me")]
    [Authorize]
    public async Task<ActionResult<UserDto>> Me()
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var user   = await _db.Users.FindAsync(userId);
        if (user == null) return NotFound();

        var recipeCount    = await _db.Recipes.CountAsync(r => r.AuthorId == userId && r.IsPublished);
        var followerCount  = await _db.Follows.CountAsync(f => f.FollowingId == userId);
        var followingCount = await _db.Follows.CountAsync(f => f.FollowerId == userId);

        return Ok(ToUserDto(user, recipeCount, followerCount, followingCount));
    }

    /// <summary>Update current user profile</summary>
    [HttpPut("me")]
    [Authorize]
    public async Task<ActionResult<UserDto>> UpdateProfile([FromBody] UpdateProfileRequest req)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var user   = await _db.Users.FindAsync(userId);
        if (user == null) return NotFound();

        if (req.DisplayName != null) user.DisplayName = req.DisplayName;
        if (req.AvatarUrl   != null) user.AvatarUrl   = req.AvatarUrl;
        if (req.Bio         != null) user.Bio         = req.Bio;
        user.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();

        var recipeCount    = await _db.Recipes.CountAsync(r => r.AuthorId == userId && r.IsPublished);
        var followerCount  = await _db.Follows.CountAsync(f => f.FollowingId == userId);
        var followingCount = await _db.Follows.CountAsync(f => f.FollowerId == userId);

        return Ok(ToUserDto(user, recipeCount, followerCount, followingCount));
    }

    private static UserDto ToUserDto(User u, int recipes, int followers, int following) =>
        new(u.Id, u.Username, u.DisplayName, u.AvatarUrl, u.Bio,
            u.IsAdmin, recipes, followers, following, u.CreatedAt);
}