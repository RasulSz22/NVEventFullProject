using System.ComponentModel.DataAnnotations;

namespace NVProjectLab.Application.Common.Pagination;

public class PaginationRequest
{
    [Range(1, 1000000)]
    public int PageNumber { get; set; } = 1;

    [Range(1, 100)]
    public int PageSize { get; set; } = 10;
}