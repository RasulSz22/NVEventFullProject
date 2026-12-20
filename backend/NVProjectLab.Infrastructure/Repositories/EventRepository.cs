using Microsoft.EntityFrameworkCore;
using NVProjectLab.Application.Common.Pagination;
using NVProjectLab.Application.DTOs.Events;
using NVProjectLab.Application.Interfaces.Repositories;
using NVProjectLab.Domain.Entities;
using NVProjectLab.Infrastructure.Data;
using NVProjectLab.Infrastructure.Extensions;

namespace NVProjectLab.Infrastructure.Repositories;

public class EventRepository : IEventRepository
{
    private readonly AppDbContext _context;

    public EventRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Event>> GetAllAsync()
    {
        return await _context.Events
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<PagedResult<Event>> GetPagedAsync(
        EventQueryParameters parameters,
        bool isAdmin)
    {
        IQueryable<Event> query = _context.Events
            .AsNoTracking();

        // Active status
        if (!isAdmin)
        {
            query = query.Where(e => e.IsActive);
        }
        else if (parameters.IsActive.HasValue)
        {
            query = query.Where(e =>
                e.IsActive == parameters.IsActive.Value);
        }

        // Searching
        if (!string.IsNullOrWhiteSpace(parameters.Search))
        {
            var search = parameters.Search.Trim();

            query = query.Where(e =>
                e.Title.Contains(search) ||
                e.Description.Contains(search));
        }

        // Location filtering
        if (!string.IsNullOrWhiteSpace(parameters.Location))
        {
            var location = parameters.Location.Trim();

            query = query.Where(e =>
                e.Location.Contains(location));
        }

        // Minimum price
        if (parameters.MinPrice.HasValue)
        {
            query = query.Where(e =>
                e.Price >= parameters.MinPrice.Value);
        }

        // Maximum price
        if (parameters.MaxPrice.HasValue)
        {
            query = query.Where(e =>
                e.Price <= parameters.MaxPrice.Value);
        }

        // Start date
        if (parameters.StartDate.HasValue)
        {
            query = query.Where(e =>
                e.EventDate >= parameters.StartDate.Value);
        }

        // End date
        if (parameters.EndDate.HasValue)
        {
            query = query.Where(e =>
                e.EventDate <= parameters.EndDate.Value);
        }

        // Sorting
        var orderedQuery = parameters.SortBy.ToLowerInvariant() switch
        {
            "title" => parameters.IsDescending
                ? query.OrderByDescending(e => e.Title)
                : query.OrderBy(e => e.Title),

            "price" => parameters.IsDescending
                ? query.OrderByDescending(e => e.Price)
                : query.OrderBy(e => e.Price),

            "capacity" => parameters.IsDescending
                ? query.OrderByDescending(e => e.Capacity)
                : query.OrderBy(e => e.Capacity),

            "createdat" => parameters.IsDescending
                ? query.OrderByDescending(e => e.CreatedAt)
                : query.OrderBy(e => e.CreatedAt),

            _ => parameters.IsDescending
                ? query.OrderByDescending(e => e.EventDate)
                : query.OrderBy(e => e.EventDate)
        };

        // Pagination
        return await orderedQuery
            .ThenBy(e => e.Id)
            .ToPagedResultAsync(
                parameters.PageNumber,
                parameters.PageSize
            );
    }

    public async Task<Event?> GetByIdAsync(int id)
    {
        return await _context.Events.FindAsync(id);
    }

    public async Task<Event> AddAsync(Event entity)
    {
        await _context.Events.AddAsync(entity);

        await _context.SaveChangesAsync();

        return entity;
    }

    public async Task UpdateAsync(Event entity)
    {
        _context.Events.Update(entity);

        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Event entity)
    {
        _context.Events.Remove(entity);

        await _context.SaveChangesAsync();
    }
}