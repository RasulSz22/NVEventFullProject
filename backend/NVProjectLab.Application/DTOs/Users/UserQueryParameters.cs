using NVProjectLab.Application.Common.Pagination;
using NVProjectLab.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace NVProjectLab.Application.DTOs.Users;

public class UserQueryParameters : PaginationRequest
{
    [MaxLength(150)]
    public string? Search { get; set; }

    public UserRole? Role { get; set; }

    public bool? IsActive { get; set; }

    public string SortBy { get; set; } = "CreatedAt";

    public bool IsDescending { get; set; } = true;
}