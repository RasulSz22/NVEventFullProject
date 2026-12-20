namespace NVProjectLab.Application.DTOs.Bookings;

public class BookingDto
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public string FullName { get; set; } = string.Empty;

    public int EventId { get; set; }

    public string EventTitle { get; set; } = string.Empty;

    public string EventLocation { get; set; } = string.Empty;

    public DateTime EventDate { get; set; }

    public int TicketCount { get; set; }

    public decimal TotalPrice { get; set; }

    public string Status { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }
}