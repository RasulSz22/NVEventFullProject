using FluentValidation;
using NVProjectLab.Application.DTOs.Users;

namespace NVProjectLab.Application.Validators.Users;

public class UserQueryParametersValidator
    : AbstractValidator<UserQueryParameters>
{
    private static readonly string[] AllowedSortFields =
    {
        "FirstName",
        "LastName",
        "Email",
        "Role",
        "CreatedAt"
    };

    public UserQueryParametersValidator()
    {
        RuleFor(x => x.PageNumber)
            .InclusiveBetween(1, 1000000)
            .WithMessage("Invalid page number.");

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 100)
            .WithMessage("Page size must be between 1 and 100.");

        RuleFor(x => x.Search)
            .MaximumLength(150)
            .WithMessage("Search cannot exceed 150 characters.");

        RuleFor(x => x.Role)
            .IsInEnum()
            .When(x => x.Role.HasValue)
            .WithMessage("Invalid user role.");

        RuleFor(x => x.SortBy)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("Sort field is required.")
            .Must(field => AllowedSortFields.Contains(
                field,
                StringComparer.OrdinalIgnoreCase))
            .WithMessage("Invalid sort field.");
    }
}