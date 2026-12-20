using NVProjectLab.Application.Common.Pagination;
using NVProjectLab.Application.DTOs.Users;
using NVProjectLab.Domain.Entities;

namespace NVProjectLab.Application.Interfaces.Repositories;

public interface IUserRepository
{
    Task<User?> GetByIdAsync(int id);

    Task<User?> GetByEmailAsync(string email);

    Task<bool> EmailExistsAsync(string email);

    Task<User> AddAsync(User user);

    Task<PagedResult<User>> GetPagedAsync(
        UserQueryParameters parameters);

    Task UpdateAsync(User user);

    Task<int> GetActiveAdminCountAsync();
}