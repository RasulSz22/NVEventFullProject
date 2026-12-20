using FluentValidation;
using NVProjectLab.Application.DTOs.Bookings;

namespace NVProjectLab.Application.Validators.Bookings;

public class CreateBookingDtoValidator
    : AbstractValidator<CreateBookingDto>
{
    public CreateBookingDtoValidator()
    {
        RuleFor(x => x.EventId)
            .GreaterThan(0)
            .WithMessage("Event ID must be greater than zero.");

        RuleFor(x => x.TicketCount)
            .InclusiveBetween(1, 10)
            .WithMessage("Ticket count must be between 1 and 10.");
    }
}