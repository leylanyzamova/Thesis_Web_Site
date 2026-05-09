using Microsoft.EntityFrameworkCore;
using RecipeShare.API.Data;
using RecipeShare.API.Models;

namespace RecipeShare.Tests.Helpers;

public static class TestDbContextFactory
{
    public static AppDbContext Create()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .EnableSensitiveDataLogging()
            .Options;

        var context = new AppDbContext(options);
        // Don't call EnsureCreated — it applies HasData seeds which conflict with test IDs
        return context;
    }

    public static async Task<AppDbContext> CreateWithSeedAsync()
    {
        var context = Create();

        var admin = new User
        {
            Id = 1, Username = "admin", Email = "admin@test.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123!"),
            DisplayName = "Admin", IsAdmin = true
        };

        var user = new User
        {
            Id = 2, Username = "testuser", Email = "user@test.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("User@1234!"),
            DisplayName = "Test User", IsAdmin = false
        };

        var category = new Category { Id = 1, Name = "Desserts", Slug = "desserts", IconEmoji = "🍰" };

        var tag = new Tag { Id = 1, Name = "Quick", Slug = "quick" };

        context.Users.AddRange(admin, user);
        context.Categories.Add(category);
        context.Tags.Add(tag);

        var recipe = new Recipe
        {
            Id = 1, Title = "Chocolate Cake", Slug = "chocolate-cake-abc123",
            Description = "Delicious cake", AuthorId = 2, CategoryId = 1,
            Difficulty = "Medium", IsPublished = true, ApprovalStatus = ApprovalStatus.Approved,
            PrepTimeMinutes = 15, CookTimeMinutes = 45, Servings = 8,
            Ingredients = new List<Ingredient>
            {
                new() { Id = 1, Name = "Flour", Amount = "2", Unit = "cups", SortOrder = 1 },
                new() { Id = 2, Name = "Sugar", Amount = "1", Unit = "cup", SortOrder = 2 }
            },
            Steps = new List<Step>
            {
                new() { Id = 1, StepNumber = 1, Instruction = "Mix dry ingredients" },
                new() { Id = 2, StepNumber = 2, Instruction = "Bake at 350F for 30 minutes" }
            },
            RecipeTags = new List<RecipeTag> { new() { TagId = 1 } }
        };

        var pendingRecipe = new Recipe
        {
            Id = 2, Title = "Pending Salad", Slug = "pending-salad-def456",
            Description = "A pending recipe", AuthorId = 2, CategoryId = 1,
            Difficulty = "Easy", IsPublished = true, ApprovalStatus = ApprovalStatus.Pending,
            Ingredients = new List<Ingredient>
            {
                new() { Id = 3, Name = "Lettuce", Amount = "1", Unit = "head", SortOrder = 1 }
            },
            Steps = new List<Step>
            {
                new() { Id = 3, StepNumber = 1, Instruction = "Chop lettuce" }
            }
        };

        context.Recipes.AddRange(recipe, pendingRecipe);
        await context.SaveChangesAsync();

        return context;
    }
}
