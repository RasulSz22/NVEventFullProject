using FluentValidation;
using NVProjectLab.Application.DTOs.Bookings;
using NVProjectLab.Domain.Enums;

namespace NVProjectLab.Application.Validators.Bookings;

public class UpdateBookingStatusDtoValidator
    : AbstractValidator<UpdateBookingStatusDto>
{
    public UpdateBookingStatusDtoValidator()
    {
        RuleFor(x => x.Status)
            .Cascade(CascadeMode.Stop)
            .IsInEnum()
            .WithMessage("Invalid booking status.")
            .NotEqual(BookingStatus.Pending)
            .WithMessage("Booking status cannot be changed to Pending.");
    }
}