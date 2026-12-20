using NVProjectLab.Domain.Enums;

namespace NVProjectLab.Application.DTOs.Bookings;

public class UpdateBookingStatusDto
{
    public BookingStatus Status { get; set; }
}