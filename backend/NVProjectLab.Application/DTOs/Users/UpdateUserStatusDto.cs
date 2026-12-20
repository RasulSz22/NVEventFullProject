using System.ComponentModel.DataAnnotations;

namespace NVProjectLab.Application.DTOs.Users;

public class UpdateUserStatusDto
{
    [Required]
    public bool? IsActive { get; set; }
}