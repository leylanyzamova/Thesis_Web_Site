namespace RecipeShare.API.DTOs;

// ── Auth ──────────────────────────────────────────────────────────────────────
public record RegisterRequest(string Username, string Email, string Password, string? DisplayName);
public record LoginRequest(string Email, string Password);
public record AuthResponse(string Token, UserDto User);

// ── User ──────────────────────────────────────────────────────────────────────
public record UserDto(int Id, string Username, string? DisplayName, string? AvatarUrl, string? Bio,
    bool IsAdmin, int RecipeCount, int FollowerCount, int FollowingCount, DateTime CreatedAt);
public record UpdateProfileRequest(string? DisplayName, string? AvatarUrl, string? Bio);

// ── Category ──────────────────────────────────────────────────────────────────
public record CategoryDto(int Id, string Name, string Slug, string? IconEmoji, int RecipeCount);

// ── Tag ───────────────────────────────────────────────────────────────────────
public record TagDto(int Id, string Name, string Slug);

// ── Recipe ────────────────────────────────────────────────────────────────────
public record RecipeListDto(
    int Id, string Title, string Slug, string? Description, string? ImageUrl,
    int? PrepTimeMinutes, int? CookTimeMinutes, int? Servings, string? Difficulty,
    double AverageRating, int RatingCount, int ViewCount, int FavoriteCount,
    UserSummaryDto Author, CategoryDto? Category, List<TagDto> Tags,
    string ApprovalStatus, string? AdminNote, DateTime CreatedAt);

public record RecipeDetailDto(
    int Id, string Title, string Slug, string? Description, string? ImageUrl,
    int? PrepTimeMinutes, int? CookTimeMinutes, int? Servings, string? Difficulty,
    double AverageRating, int RatingCount, int ViewCount, int FavoriteCount,
    UserSummaryDto Author, CategoryDto? Category, List<TagDto> Tags,
    List<IngredientDto> Ingredients, List<StepDto> Steps, List<CommentDto> Comments,
    bool IsFavorited, int? UserRating,
    string ApprovalStatus, string? AdminNote,
    DateTime CreatedAt, DateTime UpdatedAt);

public record CreateRecipeRequest(
    string Title, string? Description, string? ImageUrl,
    int? PrepTimeMinutes, int? CookTimeMinutes, int? Servings,
    string? Difficulty, int? CategoryId, bool IsPublished,
    List<CreateIngredientRequest> Ingredients,
    List<CreateStepRequest> Steps,
    List<int> TagIds);

public record UpdateRecipeRequest(
    string? Title, string? Description, string? ImageUrl,
    int? PrepTimeMinutes, int? CookTimeMinutes, int? Servings,
    string? Difficulty, int? CategoryId, bool? IsPublished,
    List<CreateIngredientRequest>? Ingredients,
    List<CreateStepRequest>? Steps,
    List<int>? TagIds);

// ── Admin ─────────────────────────────────────────────────────────────────────
public record ReviewRecipeRequest(string Action, string? Note); // Action: "approve" | "reject"

public record AdminRecipeListDto(
    int Id, string Title, string Slug, string? ImageUrl, string? Difficulty,
    UserSummaryDto Author, string ApprovalStatus, string? AdminNote,
    DateTime CreatedAt);

// ── Ingredient / Step ─────────────────────────────────────────────────────────
public record IngredientDto(int Id, string Name, string? Amount, string? Unit, int SortOrder);
public record CreateIngredientRequest(string Name, string? Amount, string? Unit, int SortOrder = 0);
public record StepDto(int Id, int StepNumber, string Instruction, string? ImageUrl);
public record CreateStepRequest(int StepNumber, string Instruction, string? ImageUrl);

// ── Comment ───────────────────────────────────────────────────────────────────
public record CommentDto(int Id, string Content, UserSummaryDto Author, DateTime CreatedAt);
public record CreateCommentRequest(string Content);

// ── Rating ────────────────────────────────────────────────────────────────────
public record RatingRequest(int Score);
public record RatingResponse(double AverageRating, int RatingCount, int UserRating);

// ── Shared ────────────────────────────────────────────────────────────────────
public record UserSummaryDto(int Id, string Username, string? DisplayName, string? AvatarUrl);

// ── Pagination ────────────────────────────────────────────────────────────────
public record PagedResult<T>(List<T> Items, int TotalCount, int Page, int PageSize, int TotalPages);

public class RecipeQueryParams
{
    public string? Search { get; set; }
    public int? CategoryId { get; set; }
    public string? Difficulty { get; set; }
    public int? TagId { get; set; }
    public string SortBy { get; set; } = "newest";
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 12;
}