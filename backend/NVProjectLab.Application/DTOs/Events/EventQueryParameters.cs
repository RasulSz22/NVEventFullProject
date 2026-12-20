using NVProjectLab.Application.Common.Pagination;
using System.ComponentModel.DataAnnotations;

namespace NVProjectLab.Application.DTOs.Events;

public class EventQueryParameters : PaginationRequest
{
    // Searching
    [MaxLength(150)]
    public string? Search { get; set; }

    // Filtering
    [MaxLength(250)]
    public string? Location { get; set; }

    [Range(typeof(decimal), "0", "9999999999999999.99",
        ParseLimitsInInvariantCulture = true)]
    public decimal? MinPrice { get; set; }

    [Range(typeof(decimal), "0", "9999999999999999.99",
        ParseLimitsInInvariantCulture = true)]
    public decimal? MaxPrice { get; set; }

    public DateTime? StartDate { get; set; }

    public DateTime? EndDate { get; set; }

    public bool? IsActive { get; set; }

    // Sorting
    public string SortBy { get; set; } = "EventDate";

    public bool IsDescending { get; set; } = false;
}