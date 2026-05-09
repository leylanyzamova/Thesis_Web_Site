using FluentAssertions;
using FluentValidation.TestHelper;
using RecipeShare.API.DTOs;
using RecipeShare.API.Validators;

namespace RecipeShare.Tests.Validators;

public class AuthValidatorTests
{
    private readonly RegisterRequestValidator _registerValidator = new();
    private readonly LoginRequestValidator _loginValidator = new();

    // ── RegisterRequest ───────────────────────────────────────────────────────

    [Fact]
    public void Register_ValidRequest_NoErrors()
    {
        var request = new RegisterRequest("testuser", "test@email.com", "Password1!", "Test");
        var result = _registerValidator.TestValidate(request);
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Theory]
    [InlineData("", "Username is required.")]
    [InlineData("ab", "Username must be at least 3 characters.")]
    [InlineData("user name", "Username can only contain letters, numbers, and underscores.")]
    [InlineData("user@name", "Username can only contain letters, numbers, and underscores.")]
    public void Register_InvalidUsername_HasError(string username, string expectedError)
    {
        var request = new RegisterRequest(username, "test@email.com", "Password1!", null);
        var result = _registerValidator.TestValidate(request);
        result.ShouldHaveValidationErrorFor(x => x.Username)
            .WithErrorMessage(expectedError);
    }

    [Theory]
    [InlineData("")]
    [InlineData("notanemail")]
    [InlineData("missing@")]
    public void Register_InvalidEmail_HasError(string email)
    {
        var request = new RegisterRequest("testuser", email, "Password1!", null);
        var result = _registerValidator.TestValidate(request);
        result.ShouldHaveValidationErrorFor(x => x.Email);
    }

    [Theory]
    [InlineData("short1!", "Password must be at least 8 characters.")]
    [InlineData("nouppercase1!", "Password must contain at least one uppercase letter.")]
    [InlineData("NOLOWERCASE1!", "Password must contain at least one lowercase letter.")]
    [InlineData("NoDigitsHere!", "Password must contain at least one digit.")]
    [InlineData("NoSpecial123", "Password must contain at least one special character.")]
    public void Register_InvalidPassword_HasError(string password, string expectedError)
    {
        var request = new RegisterRequest("testuser", "test@email.com", password, null);
        var result = _registerValidator.TestValidate(request);
        result.ShouldHaveValidationErrorFor(x => x.Password)
            .WithErrorMessage(expectedError);
    }

    // ── LoginRequest ──────────────────────────────────────────────────────────

    [Fact]
    public void Login_ValidRequest_NoErrors()
    {
        var request = new LoginRequest("test@email.com", "password");
        var result = _loginValidator.TestValidate(request);
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Login_EmptyEmail_HasError()
    {
        var request = new LoginRequest("", "password");
        var result = _loginValidator.TestValidate(request);
        result.ShouldHaveValidationErrorFor(x => x.Email);
    }

    [Fact]
    public void Login_EmptyPassword_HasError()
    {
        var request = new LoginRequest("test@email.com", "");
        var result = _loginValidator.TestValidate(request);
        result.ShouldHaveValidationErrorFor(x => x.Password);
    }
}

public class RecipeValidatorTests
{
    private readonly CreateRecipeRequestValidator _createValidator = new();
    private readonly RatingRequestValidator _ratingValidator = new();
    private readonly CreateCommentRequestValidator _commentValidator = new();

    private static CreateRecipeRequest ValidCreateRequest() => new(
        "Test Recipe", "A description", "https://example.com/img.jpg",
        15, 30, 4, "Easy", 1, true,
        new List<CreateIngredientRequest> { new("Flour", "2", "cups", 1) },
        new List<CreateStepRequest> { new(1, "Mix ingredients", null) },
        new List<int> { 1 });

    [Fact]
    public void CreateRecipe_ValidRequest_NoErrors()
    {
        var result = _createValidator.TestValidate(ValidCreateRequest());
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void CreateRecipe_EmptyTitle_HasError()
    {
        var req = new CreateRecipeRequest(
            "", null, null, null, null, null, null, null, true,
            new List<CreateIngredientRequest> { new("Salt", "1", "tsp", 1) },
            new List<CreateStepRequest> { new(1, "Step", null) },
            new List<int>());
        var result = _createValidator.TestValidate(req);
        result.ShouldHaveValidationErrorFor(x => x.Title);
    }

    [Fact]
    public void CreateRecipe_InvalidDifficulty_HasError()
    {
        var req = new CreateRecipeRequest(
            "Recipe", null, null, null, null, null, "Impossible", null, true,
            new List<CreateIngredientRequest> { new("Salt", "1", "tsp", 1) },
            new List<CreateStepRequest> { new(1, "Step", null) },
            new List<int>());
        var result = _createValidator.TestValidate(req);
        result.ShouldHaveValidationErrorFor(x => x.Difficulty);
    }

    [Fact]
    public void CreateRecipe_NoIngredients_HasError()
    {
        var req = new CreateRecipeRequest(
            "Recipe", null, null, null, null, null, "Easy", null, true,
            new List<CreateIngredientRequest>(),
            new List<CreateStepRequest> { new(1, "Step", null) },
            new List<int>());
        var result = _createValidator.TestValidate(req);
        result.ShouldHaveValidationErrorFor(x => x.Ingredients);
    }

    [Fact]
    public void CreateRecipe_NoSteps_HasError()
    {
        var req = new CreateRecipeRequest(
            "Recipe", null, null, null, null, null, "Easy", null, true,
            new List<CreateIngredientRequest> { new("Salt", "1", "tsp", 1) },
            new List<CreateStepRequest>(),
            new List<int>());
        var result = _createValidator.TestValidate(req);
        result.ShouldHaveValidationErrorFor(x => x.Steps);
    }

    [Fact]
    public void CreateRecipe_InvalidImageUrl_HasError()
    {
        var req = new CreateRecipeRequest(
            "Recipe", null, "not-a-url", null, null, null, "Easy", null, true,
            new List<CreateIngredientRequest> { new("Salt", "1", "tsp", 1) },
            new List<CreateStepRequest> { new(1, "Step", null) },
            new List<int>());
        var result = _createValidator.TestValidate(req);
        result.ShouldHaveValidationErrorFor(x => x.ImageUrl);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(6)]
    [InlineData(-1)]
    public void Rating_InvalidScore_HasError(int score)
    {
        var req = new RatingRequest(score);
        var result = _ratingValidator.TestValidate(req);
        result.ShouldHaveValidationErrorFor(x => x.Score);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(3)]
    [InlineData(5)]
    public void Rating_ValidScore_NoError(int score)
    {
        var req = new RatingRequest(score);
        var result = _ratingValidator.TestValidate(req);
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Comment_EmptyContent_HasError()
    {
        var req = new CreateCommentRequest("");
        var result = _commentValidator.TestValidate(req);
        result.ShouldHaveValidationErrorFor(x => x.Content);
    }

    [Fact]
    public void Comment_TooLong_HasError()
    {
        var req = new CreateCommentRequest(new string('a', 1001));
        var result = _commentValidator.TestValidate(req);
        result.ShouldHaveValidationErrorFor(x => x.Content);
    }

    [Fact]
    public void Comment_ValidContent_NoError()
    {
        var req = new CreateCommentRequest("Great recipe, loved it!");
        var result = _commentValidator.TestValidate(req);
        result.ShouldNotHaveAnyValidationErrors();
    }
}
