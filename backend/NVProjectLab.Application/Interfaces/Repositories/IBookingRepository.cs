using NVProjectLab.Application.Common.Pagination;
using NVProjectLab.Application.DTOs.Bookings;
using NVProjectLab.Domain.Entities;

namespace NVProjectLab.Application.Interfaces.Repositories;

public interface IBookingRepository
{
    Task<IEnumerable<Booking>> GetAllAsync();

    Task<PagedResult<Booking>> GetPagedAsync(
        BookingQueryParameters parameters,
        int? currentUserId);

    Task<Booking?> GetByIdAsync(int id);

    Task<IEnumerable<Booking>> GetByUserIdAsync(int userId);

    Task<bool> HasActiveBookingAsync(int userId, int eventId);

    Task<int> GetReservedTicketCountAsync(int eventId);

    Task<Booking> AddAsync(Booking booking);

    Task UpdateAsync(Booking booking);

    Task<bool> HasBookingsAsync(int eventId);
}