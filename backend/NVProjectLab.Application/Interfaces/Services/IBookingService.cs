using NVProjectLab.Application.Common.Pagination;
using NVProjectLab.Application.DTOs.Bookings;

namespace NVProjectLab.Application.Interfaces.Services;

public interface IBookingService
{
    Task<IEnumerable<BookingDto>> GetAllAsync();

    Task<PagedResult<BookingDto>> GetPagedAsync(
        BookingQueryParameters parameters);

    Task<PagedResult<BookingDto>> GetMyPagedBookingsAsync(
        int userId,
        BookingQueryParameters parameters);

    Task<BookingDto?> GetByIdAsync(
        int id, int userId, bool isAdmin);

    Task<IEnumerable<BookingDto>> GetMyBookingsAsync(int userId);

    Task<BookingDto> CreateAsync(
        int userId, CreateBookingDto dto);

    Task CancelAsync(int id, int userId);

    Task UpdateStatusAsync(
        int id, UpdateBookingStatusDto dto);
}