using FluentValidation;
using NVProjectLab.Application.DTOs.Events;

namespace NVProjectLab.Application.Validators.Events;

public class EventQueryParametersValidator
    : AbstractValidator<EventQueryParameters>
{
    private static readonly string[] AllowedSortFields =
    {
        "Title",
        "Price",
        "EventDate",
        "CreatedAt",
        "Capacity"
    };

    public EventQueryParametersValidator()
    {
        RuleFor(x => x.PageNumber)
            .InclusiveBetween(1, 1000000)
            .WithMessage("Invalid page number.");

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 100)
            .WithMessage("Page size must be between 1 and 100.");

        RuleFor(x => x.MinPrice)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Minimum price cannot be negative.");

        RuleFor(x => x.MaxPrice)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Maximum price cannot be negative.");

        RuleFor(x => x.MaxPrice)
            .GreaterThanOrEqualTo(x => x.MinPrice)
            .When(x => x.MinPrice.HasValue &&
                       x.MaxPrice.HasValue)
            .WithMessage(
                "Maximum price must be greater than or equal to minimum price."
            );

        RuleFor(x => x.EndDate)
            .GreaterThanOrEqualTo(x => x.StartDate)
            .When(x => x.StartDate.HasValue &&
                       x.EndDate.HasValue)
            .WithMessage(
                "End date must be greater than or equal to start date."
            );

        RuleFor(x => x.SortBy)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("Sort field is required.")
            .Must(field => AllowedSortFields.Contains(
                field,
                StringComparer.OrdinalIgnoreCase))
            .WithMessage(
                "SortBy must be Title, Price, EventDate, CreatedAt or Capacity."
            );
    }
}