using NVProjectLab.Domain.Common;
using NVProjectLab.Domain.Enums;

namespace NVProjectLab.Domain.Entities;

public class Booking : BaseEntity
{
    public int UserId { get; set; }

    public int EventId { get; set; }

    public int TicketCount { get; set; }

    public decimal TotalPrice { get; set; }

    public BookingStatus Status { get; set; } = BookingStatus.Pending;

    public User User { get; set; } = null!;

    public Event Event { get; set; } = null!;
}