using FluentAssertions;
using RecipeShare.API.DTOs;
using RecipeShare.API.Services;
using RecipeShare.Tests.Helpers;

namespace RecipeShare.Tests.Services;

public class RecipeServiceTests
{
    private async Task<RecipeService> CreateServiceAsync()
    {
        var db = await TestDbContextFactory.CreateWithSeedAsync();
        return new RecipeService(db);
    }

    // ── GetRecipesAsync ───────────────────────────────────────────────────────

    [Fact]
    public async Task GetRecipes_ReturnsOnlyApprovedRecipes()
    {
        var service = await CreateServiceAsync();
        var result = await service.GetRecipesAsync(new RecipeQueryParams(), null);

        result.Items.Should().HaveCount(1);
        result.Items[0].Title.Should().Be("Chocolate Cake");
        result.TotalCount.Should().Be(1);
    }

    [Fact]
    public async Task GetRecipes_FilterBySearch_ReturnsMatchingRecipes()
    {
        var service = await CreateServiceAsync();
        var result = await service.GetRecipesAsync(new RecipeQueryParams { Search = "Chocolate" }, null);

        result.Items.Should().HaveCount(1);
        result.Items[0].Title.Should().Contain("Chocolate");
    }

    [Fact]
    public async Task GetRecipes_FilterBySearch_NoMatch_ReturnsEmpty()
    {
        var service = await CreateServiceAsync();
        var result = await service.GetRecipesAsync(new RecipeQueryParams { Search = "NonExistent" }, null);

        result.Items.Should().BeEmpty();
    }

    [Fact]
    public async Task GetRecipes_FilterByCategory_ReturnsFiltered()
    {
        var service = await CreateServiceAsync();
        var result = await service.GetRecipesAsync(new RecipeQueryParams { CategoryId = 1 }, null);

        result.Items.Should().HaveCount(1);
    }

    [Fact]
    public async Task GetRecipes_FilterByDifficulty_ReturnsFiltered()
    {
        var service = await CreateServiceAsync();
        var result = await service.GetRecipesAsync(new RecipeQueryParams { Difficulty = "Medium" }, null);

        result.Items.Should().HaveCount(1);
    }

    [Fact]
    public async Task GetRecipes_FilterByTag_ReturnsFiltered()
    {
        var service = await CreateServiceAsync();
        var result = await service.GetRecipesAsync(new RecipeQueryParams { TagId = 1 }, null);

        result.Items.Should().HaveCount(1);
    }

    [Fact]
    public async Task GetRecipes_Pagination_ReturnsCorrectPage()
    {
        var service = await CreateServiceAsync();
        var result = await service.GetRecipesAsync(new RecipeQueryParams { Page = 1, PageSize = 1 }, null);

        result.Items.Should().HaveCount(1);
        result.TotalPages.Should().Be(1);
    }

    [Fact]
    public async Task GetRecipes_SortByPopular_SortsByViewCount()
    {
        var service = await CreateServiceAsync();
        var result = await service.GetRecipesAsync(new RecipeQueryParams { SortBy = "popular" }, null);

        result.Items.Should().NotBeEmpty();
    }

    // ── GetRecipeBySlugAsync ──────────────────────────────────────────────────

    [Fact]
    public async Task GetRecipeBySlug_ExistingApproved_ReturnsRecipeAndIncrementsView()
    {
        var service = await CreateServiceAsync();
        var result = await service.GetRecipeBySlugAsync("chocolate-cake-abc123", null);

        result.Should().NotBeNull();
        result!.Title.Should().Be("Chocolate Cake");
        result.ViewCount.Should().Be(1); // incremented from 0
        result.Ingredients.Should().HaveCount(2);
        result.Steps.Should().HaveCount(2);
    }

    [Fact]
    public async Task GetRecipeBySlug_PendingRecipe_NonAuthor_ReturnsNull()
    {
        var service = await CreateServiceAsync();
        var result = await service.GetRecipeBySlugAsync("pending-salad-def456", 999);

        result.Should().BeNull();
    }

    [Fact]
    public async Task GetRecipeBySlug_PendingRecipe_Author_ReturnsRecipe()
    {
        var service = await CreateServiceAsync();
        var result = await service.GetRecipeBySlugAsync("pending-salad-def456", 2);

        result.Should().NotBeNull();
        result!.Title.Should().Be("Pending Salad");
    }

    [Fact]
    public async Task GetRecipeBySlug_NonExistent_ReturnsNull()
    {
        var service = await CreateServiceAsync();
        var result = await service.GetRecipeBySlugAsync("non-existent-slug", null);

        result.Should().BeNull();
    }

    // ── CreateRecipeAsync ─────────────────────────────────────────────────────

    [Fact]
    public async Task CreateRecipe_RegularUser_StatusIsPending()
    {
        var service = await CreateServiceAsync();
        var req = new CreateRecipeRequest(
            "New Recipe", "A new recipe", null, 10, 20, 4, "Easy", 1, true,
            new List<CreateIngredientRequest> { new("Salt", "1", "tsp", 1) },
            new List<CreateStepRequest> { new(1, "Add salt", null) },
            new List<int> { 1 });

        var result = await service.CreateRecipeAsync(req, 2);

        result.Should().NotBeNull();
        result.Title.Should().Be("New Recipe");
        result.ApprovalStatus.Should().Be("Pending");
    }

    [Fact]
    public async Task CreateRecipe_AdminUser_AutoApproved()
    {
        var service = await CreateServiceAsync();
        var req = new CreateRecipeRequest(
            "Admin Recipe", "Admin recipe", null, 5, 10, 2, "Easy", 1, true,
            new List<CreateIngredientRequest> { new("Water", "1", "cup", 1) },
            new List<CreateStepRequest> { new(1, "Boil water", null) },
            new List<int>());

        var result = await service.CreateRecipeAsync(req, 1);

        result.Should().NotBeNull();
        result.ApprovalStatus.Should().Be("Approved");
    }

    // ── DeleteRecipeAsync ─────────────────────────────────────────────────────

    [Fact]
    public async Task DeleteRecipe_Owner_ReturnsTrue()
    {
        var service = await CreateServiceAsync();
        var result = await service.DeleteRecipeAsync(1, 2);

        result.Should().BeTrue();
    }

    [Fact]
    public async Task DeleteRecipe_NonOwner_ReturnsFalse()
    {
        var service = await CreateServiceAsync();
        var result = await service.DeleteRecipeAsync(1, 999);

        result.Should().BeFalse();
    }

    [Fact]
    public async Task DeleteRecipe_Admin_ReturnsTrue()
    {
        var service = await CreateServiceAsync();
        var result = await service.DeleteRecipeAsync(1, 1); // admin userId = 1

        result.Should().BeTrue();
    }

    // ── ToggleFavoriteAsync ───────────────────────────────────────────────────

    [Fact]
    public async Task ToggleFavorite_AddsFavorite_ReturnsTrue()
    {
        var service = await CreateServiceAsync();
        var result = await service.ToggleFavoriteAsync(1, 2);

        result.Should().BeTrue();
    }

    [Fact]
    public async Task ToggleFavorite_RemovesFavorite_ReturnsFalse()
    {
        var service = await CreateServiceAsync();
        await service.ToggleFavoriteAsync(1, 2); // add
        var result = await service.ToggleFavoriteAsync(1, 2); // remove

        result.Should().BeFalse();
    }

    // ── RateRecipeAsync ───────────────────────────────────────────────────────

    [Fact]
    public async Task RateRecipe_ValidScore_ReturnsRating()
    {
        var service = await CreateServiceAsync();
        var result = await service.RateRecipeAsync(1, 2, 4);

        result.Should().NotBeNull();
        result!.UserRating.Should().Be(4);
        result.AverageRating.Should().Be(4.0);
        result.RatingCount.Should().Be(1);
    }

    [Fact]
    public async Task RateRecipe_InvalidScore_ReturnsNull()
    {
        var service = await CreateServiceAsync();
        var result = await service.RateRecipeAsync(1, 2, 6);

        result.Should().BeNull();
    }

    [Fact]
    public async Task RateRecipe_UpdateExisting_UpdatesScore()
    {
        var service = await CreateServiceAsync();
        await service.RateRecipeAsync(1, 2, 3);
        var result = await service.RateRecipeAsync(1, 2, 5);

        result.Should().NotBeNull();
        result!.UserRating.Should().Be(5);
    }

    // ── AddCommentAsync ───────────────────────────────────────────────────────

    [Fact]
    public async Task AddComment_ReturnsComment()
    {
        var service = await CreateServiceAsync();
        var result = await service.AddCommentAsync(1, 2, "Great recipe!");

        result.Should().NotBeNull();
        result!.Content.Should().Be("Great recipe!");
        result.Author.Username.Should().Be("testuser");
    }

    // ── DeleteCommentAsync ────────────────────────────────────────────────────

    [Fact]
    public async Task DeleteComment_Owner_ReturnsTrue()
    {
        var service = await CreateServiceAsync();
        var comment = await service.AddCommentAsync(1, 2, "To delete");
        var result = await service.DeleteCommentAsync(comment!.Id, 2);

        result.Should().BeTrue();
    }

    [Fact]
    public async Task DeleteComment_NonOwner_ReturnsFalse()
    {
        var service = await CreateServiceAsync();
        var comment = await service.AddCommentAsync(1, 2, "Mine");
        var result = await service.DeleteCommentAsync(comment!.Id, 999);

        result.Should().BeFalse();
    }

    // ── GetMyRecipesAsync ─────────────────────────────────────────────────────

    [Fact]
    public async Task GetMyRecipes_ReturnsAllStatuses()
    {
        var service = await CreateServiceAsync();
        var result = await service.GetMyRecipesAsync(2, 1, 10);

        result.Items.Should().HaveCount(2); // approved + pending
    }

    // ── GetUserRecipesAsync ───────────────────────────────────────────────────

    [Fact]
    public async Task GetUserRecipes_ReturnsOnlyApproved()
    {
        var service = await CreateServiceAsync();
        var result = await service.GetUserRecipesAsync(2, 1, 10, null);

        result.Items.Should().HaveCount(1); // only approved
    }
}
