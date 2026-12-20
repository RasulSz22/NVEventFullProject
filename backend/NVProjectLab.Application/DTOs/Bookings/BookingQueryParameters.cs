using NVProjectLab.Application.Common.Pagination;
using NVProjectLab.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace NVProjectLab.Application.DTOs.Bookings;

public class BookingQueryParameters : PaginationRequest
{
    // Searching
    [MaxLength(150)]
    public string? Search { get; set; }

    // Filtering
    public BookingStatus? Status { get; set; }

    public int? EventId { get; set; }

    public int? UserId { get; set; }

    public DateTime? StartDate { get; set; }

    public DateTime? EndDate { get; set; }

    // Sorting
    public string SortBy { get; set; } = "CreatedAt";

    public bool IsDescending { get; set; } = true;
}