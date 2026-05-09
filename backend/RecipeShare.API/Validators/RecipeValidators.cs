using FluentValidation;
using RecipeShare.API.DTOs;

namespace RecipeShare.API.Validators;

public class CreateRecipeRequestValidator : AbstractValidator<CreateRecipeRequest>
{
    private static readonly string[] ValidDifficulties = { "Easy", "Medium", "Hard" };

    public CreateRecipeRequestValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Recipe title is required.")
            .MinimumLength(3).WithMessage("Title must be at least 3 characters.")
            .MaximumLength(200).WithMessage("Title must not exceed 200 characters.");

        RuleFor(x => x.Description)
            .MaximumLength(2000).WithMessage("Description must not exceed 2000 characters.")
            .When(x => x.Description != null);

        RuleFor(x => x.ImageUrl)
            .Must(url => url == null || url.StartsWith("http://") || url.StartsWith("https://"))
            .WithMessage("Image URL must be a valid HTTP/HTTPS URL.")
            .MaximumLength(2048).WithMessage("Image URL must not exceed 2048 characters.")
            .When(x => x.ImageUrl != null);

        RuleFor(x => x.PrepTimeMinutes)
            .InclusiveBetween(1, 1440).WithMessage("Prep time must be between 1 and 1440 minutes.")
            .When(x => x.PrepTimeMinutes.HasValue);

        RuleFor(x => x.CookTimeMinutes)
            .InclusiveBetween(1, 1440).WithMessage("Cook time must be between 1 and 1440 minutes.")
            .When(x => x.CookTimeMinutes.HasValue);

        RuleFor(x => x.Servings)
            .InclusiveBetween(1, 100).WithMessage("Servings must be between 1 and 100.")
            .When(x => x.Servings.HasValue);

        RuleFor(x => x.Difficulty)
            .Must(d => d == null || ValidDifficulties.Contains(d))
            .WithMessage("Difficulty must be Easy, Medium, or Hard.");

        RuleFor(x => x.Ingredients)
            .NotEmpty().WithMessage("At least one ingredient is required.")
            .Must(i => i.Count <= 50).WithMessage("Maximum 50 ingredients allowed.");

        RuleForEach(x => x.Ingredients).SetValidator(new CreateIngredientRequestValidator());

        RuleFor(x => x.Steps)
            .NotEmpty().WithMessage("At least one step is required.")
            .Must(s => s.Count <= 30).WithMessage("Maximum 30 steps allowed.");

        RuleForEach(x => x.Steps).SetValidator(new CreateStepRequestValidator());

        RuleFor(x => x.TagIds)
            .Must(t => t.Count <= 10).WithMessage("Maximum 10 tags allowed.")
            .When(x => x.TagIds != null);
    }
}

public class UpdateRecipeRequestValidator : AbstractValidator<UpdateRecipeRequest>
{
    private static readonly string[] ValidDifficulties = { "Easy", "Medium", "Hard" };

    public UpdateRecipeRequestValidator()
    {
        RuleFor(x => x.Title)
            .MinimumLength(3).WithMessage("Title must be at least 3 characters.")
            .MaximumLength(200).WithMessage("Title must not exceed 200 characters.")
            .When(x => x.Title != null);

        RuleFor(x => x.Description)
            .MaximumLength(2000).WithMessage("Description must not exceed 2000 characters.")
            .When(x => x.Description != null);

        RuleFor(x => x.ImageUrl)
            .Must(url => url == null || url.StartsWith("http://") || url.StartsWith("https://"))
            .WithMessage("Image URL must be a valid HTTP/HTTPS URL.")
            .When(x => x.ImageUrl != null);

        RuleFor(x => x.PrepTimeMinutes)
            .InclusiveBetween(1, 1440).WithMessage("Prep time must be between 1 and 1440 minutes.")
            .When(x => x.PrepTimeMinutes.HasValue);

        RuleFor(x => x.CookTimeMinutes)
            .InclusiveBetween(1, 1440).WithMessage("Cook time must be between 1 and 1440 minutes.")
            .When(x => x.CookTimeMinutes.HasValue);

        RuleFor(x => x.Servings)
            .InclusiveBetween(1, 100).WithMessage("Servings must be between 1 and 100.")
            .When(x => x.Servings.HasValue);

        RuleFor(x => x.Difficulty)
            .Must(d => d == null || ValidDifficulties.Contains(d))
            .WithMessage("Difficulty must be Easy, Medium, or Hard.");

        RuleForEach(x => x.Ingredients).SetValidator(new CreateIngredientRequestValidator())
            .When(x => x.Ingredients != null);

        RuleForEach(x => x.Steps).SetValidator(new CreateStepRequestValidator())
            .When(x => x.Steps != null);

        RuleFor(x => x.TagIds)
            .Must(t => t!.Count <= 10).WithMessage("Maximum 10 tags allowed.")
            .When(x => x.TagIds != null);
    }
}

public class CreateIngredientRequestValidator : AbstractValidator<CreateIngredientRequest>
{
    public CreateIngredientRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Ingredient name is required.")
            .MaximumLength(100).WithMessage("Ingredient name must not exceed 100 characters.");

        RuleFor(x => x.Amount)
            .MaximumLength(50).WithMessage("Amount must not exceed 50 characters.")
            .When(x => x.Amount != null);

        RuleFor(x => x.Unit)
            .MaximumLength(30).WithMessage("Unit must not exceed 30 characters.")
            .When(x => x.Unit != null);
    }
}

public class CreateStepRequestValidator : AbstractValidator<CreateStepRequest>
{
    public CreateStepRequestValidator()
    {
        RuleFor(x => x.StepNumber)
            .GreaterThan(0).WithMessage("Step number must be greater than 0.");

        RuleFor(x => x.Instruction)
            .NotEmpty().WithMessage("Step instruction is required.")
            .MaximumLength(2000).WithMessage("Step instruction must not exceed 2000 characters.");
    }
}

public class CreateCommentRequestValidator : AbstractValidator<CreateCommentRequest>
{
    public CreateCommentRequestValidator()
    {
        RuleFor(x => x.Content)
            .NotEmpty().WithMessage("Comment content is required.")
            .MinimumLength(2).WithMessage("Comment must be at least 2 characters.")
            .MaximumLength(1000).WithMessage("Comment must not exceed 1000 characters.");
    }
}

public class RatingRequestValidator : AbstractValidator<RatingRequest>
{
    public RatingRequestValidator()
    {
        RuleFor(x => x.Score)
            .InclusiveBetween(1, 5).WithMessage("Rating score must be between 1 and 5.");
    }
}

public class ReviewRecipeRequestValidator : AbstractValidator<ReviewRecipeRequest>
{
    public ReviewRecipeRequestValidator()
    {
        RuleFor(x => x.Action)
            .NotEmpty().WithMessage("Action is required.")
            .Must(a => a == "approve" || a == "reject")
            .WithMessage("Action must be 'approve' or 'reject'.");

        RuleFor(x => x.Note)
            .NotEmpty().WithMessage("A note is required when rejecting a recipe.")
            .When(x => x.Action == "reject");

        RuleFor(x => x.Note)
            .MaximumLength(500).WithMessage("Note must not exceed 500 characters.")
            .When(x => x.Note != null);
    }
}
