using FluentValidation;
using NVProjectLab.Application.DTOs.Bookings;

namespace NVProjectLab.Application.Validators.Bookings;

public class BookingQueryParametersValidator
    : AbstractValidator<BookingQueryParameters>
{
    private static readonly string[] AllowedSortFields =
    {
        "CreatedAt",
        "TotalPrice",
        "TicketCount",
        "Status",
        "EventDate"
    };

    public BookingQueryParametersValidator()
    {
        RuleFor(x => x.PageNumber)
            .InclusiveBetween(1, 1000000)
            .WithMessage("Invalid page number.");

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 100)
            .WithMessage("Page size must be between 1 and 100.");

        RuleFor(x => x.EventId)
            .GreaterThan(0)
            .When(x => x.EventId.HasValue)
            .WithMessage("Invalid event ID.");

        RuleFor(x => x.UserId)
            .GreaterThan(0)
            .When(x => x.UserId.HasValue)
            .WithMessage("Invalid user ID.");

        RuleFor(x => x.Status)
            .IsInEnum()
            .When(x => x.Status.HasValue)
            .WithMessage("Invalid booking status.");

        RuleFor(x => x.EndDate)
            .GreaterThanOrEqualTo(x => x.StartDate)
            .When(x => x.StartDate.HasValue &&
                       x.EndDate.HasValue)
            .WithMessage(
                "End date cannot be earlier than start date."
            );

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