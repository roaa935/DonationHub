using FluentValidation;

namespace DonationHub.Application.Features.Authentication.Register;

public class RegisterValidator : AbstractValidator<RegisterCommand>
{
    public RegisterValidator()
    {
        RuleFor(x => x.Request.Email)
            .NotEmpty()
            .EmailAddress()
            .MaximumLength(256);

        RuleFor(x => x.Request.FullName)
            .NotEmpty();

        RuleFor(x => x.Request.Password)
            .NotEmpty()
            .MinimumLength(8)
            .Matches("[A-Z]")
            .WithMessage("Password must contain an uppercase letter.")
            .Matches("[a-z]")
            .WithMessage("Password must contain a lowercase letter.")
            .Matches("[0-9]")
            .WithMessage("Password must contain a digit.");

        RuleFor(x => x.Request.PreferredLanguage)
            .Must(language =>
                string.IsNullOrWhiteSpace(language) ||
                language.Trim().ToLowerInvariant() is "en" or "ar")
            .WithMessage("Preferred language must be en or ar.");
    }
}