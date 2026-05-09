using Microsoft.EntityFrameworkCore;
using RecipeShare.API.Data;
using RecipeShare.API.DTOs;
using RecipeShare.API.Models;

namespace RecipeShare.API.Services;

public interface IRecipeService
{
    Task<PagedResult<RecipeListDto>> GetRecipesAsync(RecipeQueryParams q, int? currentUserId);
    Task<RecipeDetailDto?> GetRecipeBySlugAsync(string slug, int? currentUserId);
    Task<RecipeDetailDto> CreateRecipeAsync(CreateRecipeRequest req, int authorId);
    Task<RecipeDetailDto?> UpdateRecipeAsync(int id, UpdateRecipeRequest req, int userId);
    Task<bool> DeleteRecipeAsync(int id, int userId);
    Task<bool> ToggleFavoriteAsync(int recipeId, int userId);
    Task<RatingResponse?> RateRecipeAsync(int recipeId, int userId, int score);
    Task<CommentDto?> AddCommentAsync(int recipeId, int userId, string content);
    Task<bool> DeleteCommentAsync(int commentId, int userId);
    Task<PagedResult<RecipeListDto>> GetUserRecipesAsync(int userId, int page, int pageSize, int? currentUserId);
    Task<PagedResult<RecipeListDto>> GetFavoriteRecipesAsync(int userId, int page, int pageSize, int? currentUserId);
    // Author can see their own pending/rejected recipes
    Task<PagedResult<RecipeListDto>> GetMyRecipesAsync(int userId, int page, int pageSize);
}

public class RecipeService : IRecipeService
{
    private readonly AppDbContext _db;
    public RecipeService(AppDbContext db) => _db = db;

    // ── Helpers ───────────────────────────────────────────────────────────────
    private static string GenerateSlug(string title)
    {
        var slug = title.ToLower().Replace(" ", "-").Replace("'", "").Replace("\"", "");
        slug = System.Text.RegularExpressions.Regex.Replace(slug, @"[^a-z0-9\-]", "");
        return slug + "-" + Guid.NewGuid().ToString("N")[..6];
    }

    // Ensure image URLs are valid - reject plain words like "manty"
    private static string? SanitizeImageUrl(string? url)
    {
        if (string.IsNullOrWhiteSpace(url)) return null;
        if (url.StartsWith("http://") || url.StartsWith("https://")) return url;
        return null; // plain words are not valid URLs
    }

    private static UserSummaryDto ToUserSummary(User u) =>
        new(u.Id, u.Username, u.DisplayName, u.AvatarUrl);

    private static CategoryDto ToCategoryDto(Category c, int recipeCount = 0) =>
        new(c.Id, c.Name, c.Slug, c.IconEmoji, recipeCount);

    private static IngredientDto ToIngDto(Ingredient i) =>
        new(i.Id, i.Name, i.Amount, i.Unit, i.SortOrder);

    private static StepDto ToStepDto(Step s) =>
        new(s.Id, s.StepNumber, s.Instruction, s.ImageUrl);

    private static CommentDto ToCommentDto(Comment c) =>
        new(c.Id, c.Content, ToUserSummary(c.Author), c.CreatedAt);

    // Only show approved recipes publicly
    private IQueryable<Recipe> BaseQuery() => _db.Recipes
        .Include(r => r.Author)
        .Include(r => r.Category)
        .Include(r => r.Ratings)
        .Include(r => r.Favorites)
        .Include(r => r.RecipeTags).ThenInclude(rt => rt.Tag)
        .Where(r => r.IsPublished && r.ApprovalStatus == ApprovalStatus.Approved);

    private RecipeListDto ToListDto(Recipe r) => new(
        r.Id, r.Title, r.Slug, r.Description, r.ImageUrl,
        r.PrepTimeMinutes, r.CookTimeMinutes, r.Servings, r.Difficulty,
        r.Ratings.Any() ? r.Ratings.Average(x => x.Score) : 0,
        r.Ratings.Count, r.ViewCount, r.Favorites.Count,
        ToUserSummary(r.Author),
        r.Category != null ? ToCategoryDto(r.Category) : null,
        r.RecipeTags.Select(rt => new TagDto(rt.Tag.Id, rt.Tag.Name, rt.Tag.Slug)).ToList(),
        r.ApprovalStatus.ToString(), r.AdminNote,
        r.CreatedAt
    );

    // ── Public queries ────────────────────────────────────────────────────────
    public async Task<PagedResult<RecipeListDto>> GetRecipesAsync(RecipeQueryParams q, int? currentUserId)
    {
        var query = BaseQuery();

        if (!string.IsNullOrWhiteSpace(q.Search))
            query = query.Where(r => r.Title.Contains(q.Search) ||
                (r.Description != null && r.Description.Contains(q.Search)));

        if (q.CategoryId.HasValue)
            query = query.Where(r => r.CategoryId == q.CategoryId);

        if (!string.IsNullOrWhiteSpace(q.Difficulty))
            query = query.Where(r => r.Difficulty == q.Difficulty);

        if (q.TagId.HasValue)
            query = query.Where(r => r.RecipeTags.Any(rt => rt.TagId == q.TagId));

        query = q.SortBy switch
        {
            "popular" => query.OrderByDescending(r => r.ViewCount),
            "rating"  => query.OrderByDescending(r => r.Ratings.Average(x => (double?)x.Score) ?? 0),
            _         => query.OrderByDescending(r => r.CreatedAt)
        };

        var total = await query.CountAsync();
        var items = await query.Skip((q.Page - 1) * q.PageSize).Take(q.PageSize).ToListAsync();

        return new PagedResult<RecipeListDto>(
            items.Select(ToListDto).ToList(),
            total, q.Page, q.PageSize,
            (int)Math.Ceiling(total / (double)q.PageSize));
    }

    public async Task<RecipeDetailDto?> GetRecipeBySlugAsync(string slug, int? currentUserId)
    {
        var recipe = await _db.Recipes
            .Include(r => r.Author)
            .Include(r => r.Category)
            .Include(r => r.Ingredients.OrderBy(i => i.SortOrder))
            .Include(r => r.Steps.OrderBy(s => s.StepNumber))
            .Include(r => r.Comments).ThenInclude(c => c.Author)
            .Include(r => r.Ratings)
            .Include(r => r.Favorites)
            .Include(r => r.RecipeTags).ThenInclude(rt => rt.Tag)
            .FirstOrDefaultAsync(r => r.Slug == slug &&
                (r.ApprovalStatus == ApprovalStatus.Approved ||
                 r.AuthorId == currentUserId));  // author can preview their own

        if (recipe == null) return null;

        recipe.ViewCount++;
        await _db.SaveChangesAsync();

        var isFav = currentUserId.HasValue && recipe.Favorites.Any(f => f.UserId == currentUserId);
        var userRating = currentUserId.HasValue
            ? recipe.Ratings.FirstOrDefault(r => r.UserId == currentUserId)?.Score
            : null;

        return new RecipeDetailDto(
            recipe.Id, recipe.Title, recipe.Slug, recipe.Description, recipe.ImageUrl,
            recipe.PrepTimeMinutes, recipe.CookTimeMinutes, recipe.Servings, recipe.Difficulty,
            recipe.Ratings.Any() ? recipe.Ratings.Average(x => x.Score) : 0,
            recipe.Ratings.Count, recipe.ViewCount, recipe.Favorites.Count,
            ToUserSummary(recipe.Author),
            recipe.Category != null ? ToCategoryDto(recipe.Category) : null,
            recipe.RecipeTags.Select(rt => new TagDto(rt.Tag.Id, rt.Tag.Name, rt.Tag.Slug)).ToList(),
            recipe.Ingredients.Select(ToIngDto).ToList(),
            recipe.Steps.Select(ToStepDto).ToList(),
            recipe.Comments.Select(ToCommentDto).ToList(),
            isFav, userRating,
            recipe.ApprovalStatus.ToString(), recipe.AdminNote,
            recipe.CreatedAt, recipe.UpdatedAt
        );
    }

    // ── Mutations ─────────────────────────────────────────────────────────────
    public async Task<RecipeDetailDto> CreateRecipeAsync(CreateRecipeRequest req, int authorId)
    {
        // Check if author is admin → auto-approve
        var author = await _db.Users.FindAsync(authorId);
        var autoApprove = author?.IsAdmin == true;

        var recipe = new Recipe
        {
            Title = req.Title,
            Slug = GenerateSlug(req.Title),
            Description = req.Description,
            ImageUrl = SanitizeImageUrl(req.ImageUrl),
            PrepTimeMinutes = req.PrepTimeMinutes,
            CookTimeMinutes = req.CookTimeMinutes,
            Servings = req.Servings,
            Difficulty = req.Difficulty,
            CategoryId = req.CategoryId,
            IsPublished = req.IsPublished,
            AuthorId = authorId,
            ApprovalStatus = autoApprove ? ApprovalStatus.Approved : ApprovalStatus.Pending,
            Ingredients = req.Ingredients.Select(i => new Ingredient
                { Name = i.Name, Amount = i.Amount, Unit = i.Unit, SortOrder = i.SortOrder }).ToList(),
            Steps = req.Steps.Select(s => new Step
                { StepNumber = s.StepNumber, Instruction = s.Instruction, ImageUrl = s.ImageUrl }).ToList(),
            RecipeTags = req.TagIds.Select(tid => new RecipeTag { TagId = tid }).ToList()
        };

        _db.Recipes.Add(recipe);
        await _db.SaveChangesAsync();

        return (await GetRecipeBySlugAsync(recipe.Slug, authorId))!;
    }

    public async Task<RecipeDetailDto?> UpdateRecipeAsync(int id, UpdateRecipeRequest req, int userId)
    {
        var recipe = await _db.Recipes
            .Include(r => r.Ingredients).Include(r => r.Steps).Include(r => r.RecipeTags)
            .FirstOrDefaultAsync(r => r.Id == id && r.AuthorId == userId);

        if (recipe == null) return null;

        if (req.Title != null) { recipe.Title = req.Title; recipe.Slug = GenerateSlug(req.Title); }
        if (req.Description != null) recipe.Description = req.Description;
        if (req.ImageUrl != null) recipe.ImageUrl = SanitizeImageUrl(req.ImageUrl);
        if (req.PrepTimeMinutes.HasValue) recipe.PrepTimeMinutes = req.PrepTimeMinutes;
        if (req.CookTimeMinutes.HasValue) recipe.CookTimeMinutes = req.CookTimeMinutes;
        if (req.Servings.HasValue) recipe.Servings = req.Servings;
        if (req.Difficulty != null) recipe.Difficulty = req.Difficulty;
        if (req.CategoryId.HasValue) recipe.CategoryId = req.CategoryId;
        if (req.IsPublished.HasValue) recipe.IsPublished = req.IsPublished.Value;
        recipe.UpdatedAt = DateTime.UtcNow;
        // Re-submit for review on edit
        recipe.ApprovalStatus = ApprovalStatus.Pending;
        recipe.AdminNote = null;

        if (req.Ingredients != null)
        {
            _db.Ingredients.RemoveRange(recipe.Ingredients);
            recipe.Ingredients = req.Ingredients.Select(i => new Ingredient
                { Name = i.Name, Amount = i.Amount, Unit = i.Unit, SortOrder = i.SortOrder }).ToList();
        }
        if (req.Steps != null)
        {
            _db.Steps.RemoveRange(recipe.Steps);
            recipe.Steps = req.Steps.Select(s => new Step
                { StepNumber = s.StepNumber, Instruction = s.Instruction, ImageUrl = s.ImageUrl }).ToList();
        }
        if (req.TagIds != null)
        {
            _db.RecipeTags.RemoveRange(recipe.RecipeTags);
            recipe.RecipeTags = req.TagIds.Select(tid => new RecipeTag { TagId = tid }).ToList();
        }

        await _db.SaveChangesAsync();
        return await GetRecipeBySlugAsync(recipe.Slug, userId);
    }

    public async Task<bool> DeleteRecipeAsync(int id, int userId)
    {
        var user = await _db.Users.FindAsync(userId);
        var recipe = await _db.Recipes.FirstOrDefaultAsync(r => r.Id == id &&
            (r.AuthorId == userId || (user != null && user.IsAdmin)));
        if (recipe == null) return false;
        _db.Recipes.Remove(recipe);
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ToggleFavoriteAsync(int recipeId, int userId)
    {
        var fav = await _db.Favorites.FindAsync(userId, recipeId);
        if (fav != null) { _db.Favorites.Remove(fav); await _db.SaveChangesAsync(); return false; }
        _db.Favorites.Add(new Favorite { UserId = userId, RecipeId = recipeId });
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<RatingResponse?> RateRecipeAsync(int recipeId, int userId, int score)
    {
        if (score < 1 || score > 5) return null;
        var existing = await _db.Ratings.FirstOrDefaultAsync(r => r.RecipeId == recipeId && r.UserId == userId);
        if (existing != null) existing.Score = score;
        else _db.Ratings.Add(new Rating { RecipeId = recipeId, UserId = userId, Score = score });
        await _db.SaveChangesAsync();
        var ratings = await _db.Ratings.Where(r => r.RecipeId == recipeId).ToListAsync();
        return new RatingResponse(ratings.Average(r => r.Score), ratings.Count, score);
    }

    public async Task<CommentDto?> AddCommentAsync(int recipeId, int userId, string content)
    {
        var comment = new Comment { RecipeId = recipeId, AuthorId = userId, Content = content };
        _db.Comments.Add(comment);
        await _db.SaveChangesAsync();
        var full = await _db.Comments.Include(c => c.Author).FirstOrDefaultAsync(c => c.Id == comment.Id);
        return full != null ? ToCommentDto(full) : null;
    }

    public async Task<bool> DeleteCommentAsync(int commentId, int userId)
    {
        var comment = await _db.Comments.FirstOrDefaultAsync(c => c.Id == commentId && c.AuthorId == userId);
        if (comment == null) return false;
        _db.Comments.Remove(comment);
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<PagedResult<RecipeListDto>> GetUserRecipesAsync(int userId, int page, int pageSize, int? currentUserId)
    {
        var query = BaseQuery().Where(r => r.AuthorId == userId).OrderByDescending(r => r.CreatedAt);
        var total = await query.CountAsync();
        var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return new PagedResult<RecipeListDto>(items.Select(ToListDto).ToList(), total, page, pageSize,
            (int)Math.Ceiling(total / (double)pageSize));
    }

    public async Task<PagedResult<RecipeListDto>> GetFavoriteRecipesAsync(int userId, int page, int pageSize, int? currentUserId)
    {
        var query = BaseQuery().Where(r => r.Favorites.Any(f => f.UserId == userId)).OrderByDescending(r => r.CreatedAt);
        var total = await query.CountAsync();
        var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return new PagedResult<RecipeListDto>(items.Select(ToListDto).ToList(), total, page, pageSize,
            (int)Math.Ceiling(total / (double)pageSize));
    }

    public async Task<PagedResult<RecipeListDto>> GetMyRecipesAsync(int userId, int page, int pageSize)
    {
        var query = _db.Recipes
            .Include(r => r.Author).Include(r => r.Category)
            .Include(r => r.Ratings).Include(r => r.Favorites)
            .Include(r => r.RecipeTags).ThenInclude(rt => rt.Tag)
            .Where(r => r.AuthorId == userId)
            .OrderByDescending(r => r.CreatedAt);

        var total = await query.CountAsync();
        var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return new PagedResult<RecipeListDto>(items.Select(ToListDto).ToList(), total, page, pageSize,
            (int)Math.Ceiling(total / (double)pageSize));
    }
}