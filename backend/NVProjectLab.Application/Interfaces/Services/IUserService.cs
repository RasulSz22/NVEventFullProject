using NVProjectLab.Application.Common.Pagination;
using NVProjectLab.Application.DTOs.Users;

namespace NVProjectLab.Application.Interfaces.Services;

public interface IUserService
{
    Task<PagedResult<UserDto>> GetPagedAsync(
        UserQueryParameters parameters);

    Task<UserDto> GetByIdAsync(int id);

    Task UpdateRoleAsync(
        int id,
        int currentUserId,
        UpdateUserRoleDto dto);

    Task UpdateStatusAsync(
        int id,
        int currentUserId,
        UpdateUserStatusDto dto);
}