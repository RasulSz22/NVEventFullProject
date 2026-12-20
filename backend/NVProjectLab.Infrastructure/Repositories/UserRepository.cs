using Microsoft.EntityFrameworkCore;
using NVProjectLab.Application.Common.Pagination;
using NVProjectLab.Application.DTOs.Users;
using NVProjectLab.Application.Interfaces.Repositories;
using NVProjectLab.Domain.Entities;
using NVProjectLab.Domain.Enums;
using NVProjectLab.Infrastructure.Data;
using NVProjectLab.Infrastructure.Extensions;

namespace NVProjectLab.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly AppDbContext _context;

    public UserRepository(AppDbContext context)
    {
        _context = context;
    }

    // Get User By Id
    public async Task<User?> GetByIdAsync(int id)
    {
        return await _context.Users.FindAsync(id);
    }

    // Get User By Email
    public async Task<User?> GetByEmailAsync(string email)
    {
        return await _context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Email == email);
    }

    // Check Email
    public async Task<bool> EmailExistsAsync(string email)
    {
        return await _context.Users
            .AnyAsync(u => u.Email == email);
    }

    // Add User
    public async Task<User> AddAsync(User user)
    {
        await _context.Users.AddAsync(user);

        await _context.SaveChangesAsync();

        return user;
    }

    // Get Paged Users
    public async Task<PagedResult<User>> GetPagedAsync(
        UserQueryParameters parameters)
    {
        IQueryable<User> query = _context.Users
            .AsNoTracking();

        // Searching
        if (!string.IsNullOrWhiteSpace(parameters.Search))
        {
            var search = parameters.Search.Trim();

            query = query.Where(u =>
                u.FirstName.Contains(search) ||
                u.LastName.Contains(search) ||
                u.Email.Contains(search));
        }

        // Role Filtering
        if (parameters.Role.HasValue)
        {
            query = query.Where(u =>
                u.Role == parameters.Role.Value);
        }

        // Active Status Filtering
        if (parameters.IsActive.HasValue)
        {
            query = query.Where(u =>
                u.IsActive == parameters.IsActive.Value);
        }

        // Sorting
        var orderedQuery = parameters.SortBy.ToLowerInvariant() switch
        {
            "firstname" => parameters.IsDescending
                ? query.OrderByDescending(u => u.FirstName)
                : query.OrderBy(u => u.FirstName),

            "lastname" => parameters.IsDescending
                ? query.OrderByDescending(u => u.LastName)
                : query.OrderBy(u => u.LastName),

            "email" => parameters.IsDescending
                ? query.OrderByDescending(u => u.Email)
                : query.OrderBy(u => u.Email),

            "role" => parameters.IsDescending
                ? query.OrderByDescending(u => u.Role)
                : query.OrderBy(u => u.Role),

            _ => parameters.IsDescending
                ? query.OrderByDescending(u => u.CreatedAt)
                : query.OrderBy(u => u.CreatedAt)
        };

        // Pagination
        return await orderedQuery
            .ThenBy(u => u.Id)
            .ToPagedResultAsync(
                parameters.PageNumber,
                parameters.PageSize
            );
    }

    // Update User
    public async Task UpdateAsync(User user)
    {
        _context.Users.Update(user);

        await _context.SaveChangesAsync();
    }

    // Get Active Admin Count
    public async Task<int> GetActiveAdminCountAsync()
    {
        return await _context.Users
            .CountAsync(u =>
                u.Role == UserRole.Admin &&
                u.IsActive);
    }
}