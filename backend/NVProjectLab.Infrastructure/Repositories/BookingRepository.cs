using Microsoft.EntityFrameworkCore;
using NVProjectLab.Application.Interfaces.Repositories;
using NVProjectLab.Domain.Entities;
using NVProjectLab.Domain.Enums;
using NVProjectLab.Infrastructure.Data;
using NVProjectLab.Application.Common.Pagination;
using NVProjectLab.Application.DTOs.Bookings;
using NVProjectLab.Infrastructure.Extensions;

namespace NVProjectLab.Infrastructure.Repositories;

public class BookingRepository : IBookingRepository
{
    private readonly AppDbContext _context;

    public BookingRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<Booking>> GetPagedAsync(
    BookingQueryParameters parameters,
    int? currentUserId)
    {
        IQueryable<Booking> query = _context.Bookings
            .AsNoTracking()
            .Include(b => b.User)
            .Include(b => b.Event);

        // User filtering
        if (currentUserId.HasValue)
        {
            query = query.Where(b =>
                b.UserId == currentUserId.Value);
        }
        else if (parameters.UserId.HasValue)
        {
            query = query.Where(b =>
                b.UserId == parameters.UserId.Value);
        }

        // Searching
        if (!string.IsNullOrWhiteSpace(parameters.Search))
        {
            var search = parameters.Search.Trim();

            query = query.Where(b =>
                b.Event.Title.Contains(search));
        }

        // Status filtering
        if (parameters.Status.HasValue)
        {
            query = query.Where(b =>
                b.Status == parameters.Status.Value);
        }

        // Event filtering
        if (parameters.EventId.HasValue)
        {
            query = query.Where(b =>
                b.EventId == parameters.EventId.Value);
        }

        // Start date filtering
        if (parameters.StartDate.HasValue)
        {
            query = query.Where(b =>
                b.CreatedAt >= parameters.StartDate.Value);
        }

        // End date filtering
        if (parameters.EndDate.HasValue)
        {
            var endDate = parameters.EndDate.Value;

            if (endDate.TimeOfDay == TimeSpan.Zero &&
                endDate.Date < DateTime.MaxValue.Date)
            {
                var nextDay = endDate.Date.AddDays(1);

                query = query.Where(b =>
                    b.CreatedAt < nextDay);
            }
            else
            {
                query = query.Where(b =>
                    b.CreatedAt <= endDate);
            }
        }

        // Sorting
        var orderedQuery = parameters.SortBy.ToLowerInvariant() switch
        {
            "totalprice" => parameters.IsDescending
                ? query.OrderByDescending(b => b.TotalPrice)
                : query.OrderBy(b => b.TotalPrice),

            "ticketcount" => parameters.IsDescending
                ? query.OrderByDescending(b => b.TicketCount)
                : query.OrderBy(b => b.TicketCount),

            "status" => parameters.IsDescending
                ? query.OrderByDescending(b => b.Status)
                : query.OrderBy(b => b.Status),

            "eventdate" => parameters.IsDescending
                ? query.OrderByDescending(b => b.Event.EventDate)
                : query.OrderBy(b => b.Event.EventDate),

            _ => parameters.IsDescending
                ? query.OrderByDescending(b => b.CreatedAt)
                : query.OrderBy(b => b.CreatedAt)
        };

        // Pagination
        return await orderedQuery
            .ThenBy(b => b.Id)
            .ToPagedResultAsync(
                parameters.PageNumber,
                parameters.PageSize
            );
    }

    public async Task<IEnumerable<Booking>> GetAllAsync()
    {
        return await _context.Bookings
            .AsNoTracking()
            .Include(b => b.User)
            .Include(b => b.Event)
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync();
    }

    public async Task<Booking?> GetByIdAsync(int id)
    {
        return await _context.Bookings
            .Include(b => b.User)
            .Include(b => b.Event)
            .FirstOrDefaultAsync(b => b.Id == id);
    }

    public async Task<IEnumerable<Booking>> GetByUserIdAsync(
        int userId)
    {
        return await _context.Bookings
            .AsNoTracking()
            .Include(b => b.User)
            .Include(b => b.Event)
            .Where(b => b.UserId == userId)
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync();
    }

    public async Task<bool> HasActiveBookingAsync(
        int userId, int eventId)
    {
        return await _context.Bookings
            .AnyAsync(b =>
                b.UserId == userId &&
                b.EventId == eventId &&
                b.Status != BookingStatus.Cancelled);
    }

    public async Task<int> GetReservedTicketCountAsync(
        int eventId)
    {
        return await _context.Bookings
            .Where(b =>
                b.EventId == eventId &&
                b.Status != BookingStatus.Cancelled)
            .SumAsync(b => b.TicketCount);
    }

    public async Task<Booking> AddAsync(Booking booking)
    {
        await _context.Bookings.AddAsync(booking);

        await _context.SaveChangesAsync();

        await _context.Entry(booking)
            .Reference(b => b.User)
            .LoadAsync();

        await _context.Entry(booking)
            .Reference(b => b.Event)
            .LoadAsync();

        return booking;
    }

    public async Task UpdateAsync(Booking booking)
    {
        _context.Bookings.Update(booking);

        await _context.SaveChangesAsync();
    }

    public async Task<bool> HasBookingsAsync(int eventId)
    {
        return await _context.Bookings
            .AnyAsync(b => b.EventId == eventId);
    }
}