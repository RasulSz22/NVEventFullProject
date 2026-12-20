using FluentValidation;
using NVProjectLab.Application.Common.Pagination;
using NVProjectLab.Application.DTOs.Bookings;
using NVProjectLab.Application.Exceptions;
using NVProjectLab.Application.Interfaces.Repositories;
using NVProjectLab.Application.Interfaces.Services;
using NVProjectLab.Domain.Entities;
using NVProjectLab.Domain.Enums;

namespace NVProjectLab.Application.Services;

public class BookingService : IBookingService
{
    private readonly IBookingRepository _bookingRepository;
    private readonly IEventRepository _eventRepository;
    private readonly ITransactionService _transactionService;
    private readonly IValidator<CreateBookingDto> _createValidator;
    private readonly IValidator<UpdateBookingStatusDto> _statusValidator;
    private readonly IValidator<BookingQueryParameters> _queryValidator;

    public BookingService(
        IBookingRepository bookingRepository,
        IEventRepository eventRepository,
        ITransactionService transactionService,
        IValidator<CreateBookingDto> createValidator,
        IValidator<UpdateBookingStatusDto> statusValidator,
        IValidator<BookingQueryParameters> queryValidator)
    {
        _bookingRepository = bookingRepository;
        _eventRepository = eventRepository;
        _transactionService = transactionService;
        _createValidator = createValidator;
        _statusValidator = statusValidator;
        _queryValidator = queryValidator;
    }

    // Get All Bookings
    public async Task<IEnumerable<BookingDto>> GetAllAsync()
    {
        var bookings = await _bookingRepository.GetAllAsync();

        return bookings.Select(MapToDto).ToList();
    }

    // Get Paged Bookings - Admin
    public async Task<PagedResult<BookingDto>> GetPagedAsync(
        BookingQueryParameters parameters)
    {
        await _queryValidator.ValidateAndThrowAsync(parameters);

        var result = await _bookingRepository
            .GetPagedAsync(parameters, null);

        return MapToPagedResult(result);
    }

    // Get My Paged Bookings - User
    public async Task<PagedResult<BookingDto>> GetMyPagedBookingsAsync(
        int userId,
        BookingQueryParameters parameters)
    {
        await _queryValidator.ValidateAndThrowAsync(parameters);

        var result = await _bookingRepository
            .GetPagedAsync(parameters, userId);

        return MapToPagedResult(result);
    }

    // Get Booking By Id
    public async Task<BookingDto?> GetByIdAsync(
        int id, int userId, bool isAdmin)
    {
        var booking = await _bookingRepository.GetByIdAsync(id);

        if (booking is null)
            return null;

        if (booking.UserId != userId && !isAdmin)
            return null;

        return MapToDto(booking);
    }

    // Get My Bookings
    public async Task<IEnumerable<BookingDto>> GetMyBookingsAsync(
        int userId)
    {
        var bookings = await _bookingRepository
            .GetByUserIdAsync(userId);

        return bookings.Select(MapToDto).ToList();
    }

    // Create Booking
    public async Task<BookingDto> CreateAsync(
        int userId, CreateBookingDto dto)
    {
        await _createValidator.ValidateAndThrowAsync(dto);

        return await _transactionService.ExecuteAsync(async () =>
        {
            var eventEntity = await _eventRepository
                .GetByIdAsync(dto.EventId);

            if (eventEntity is null)
                throw new NotFoundException(
                    "Event not found."
                );

            if (!eventEntity.IsActive)
                throw new BusinessException(
                    "Event is not active."
                );

            if (eventEntity.EventDate <= DateTime.UtcNow)
                throw new BusinessException(
                    "Event has already started."
                );

            var hasActiveBooking = await _bookingRepository
                .HasActiveBookingAsync(userId, dto.EventId);

            if (hasActiveBooking)
                throw new BusinessException(
                    "You already have an active booking."
                );

            var reservedTickets = await _bookingRepository
                .GetReservedTicketCountAsync(dto.EventId);

            var availableTickets =
                eventEntity.Capacity - reservedTickets;

            if (dto.TicketCount > availableTickets)
                throw new BusinessException(
                    "Not enough available tickets."
                );

            var booking = new Booking
            {
                UserId = userId,
                EventId = dto.EventId,
                TicketCount = dto.TicketCount,
                TotalPrice = eventEntity.Price * dto.TicketCount,
                Status = BookingStatus.Pending
            };

            var createdBooking = await _bookingRepository
                .AddAsync(booking);

            return MapToDto(createdBooking);
        });
    }

    // Cancel Booking
    public async Task CancelAsync(int id, int userId)
    {
        await _transactionService.ExecuteAsync(async () =>
        {
            var booking = await _bookingRepository.GetByIdAsync(id);

            if (booking is null || booking.UserId != userId)
                throw new NotFoundException(
                    "Booking not found."
                );

            if (booking.Status == BookingStatus.Cancelled)
                throw new BusinessException(
                    "Booking is already cancelled."
                );

            if (booking.Event.EventDate <= DateTime.UtcNow)
                throw new BusinessException(
                    "Cannot cancel a booking after the event has started."
                );

            booking.Status = BookingStatus.Cancelled;

            await _bookingRepository.UpdateAsync(booking);

            return true;
        });
    }

    // Update Booking Status - Admin
    public async Task UpdateStatusAsync(
        int id, UpdateBookingStatusDto dto)
    {
        await _statusValidator.ValidateAndThrowAsync(dto);

        await _transactionService.ExecuteAsync(async () =>
        {
            var booking = await _bookingRepository.GetByIdAsync(id);

            if (booking is null)
                throw new NotFoundException(
                    "Booking not found."
                );

            if (booking.Status == BookingStatus.Cancelled)
                throw new BusinessException(
                    "Cancelled booking cannot be modified."
                );

            if (booking.Status == dto.Status)
                throw new BusinessException(
                    "Booking already has this status."
                );

            if (dto.Status == BookingStatus.Confirmed &&
                (!booking.Event.IsActive ||
                 booking.Event.EventDate <= DateTime.UtcNow))
            {
                throw new BusinessException(
                    "This event is no longer available."
                );
            }

            booking.Status = dto.Status;

            await _bookingRepository.UpdateAsync(booking);

            return true;
        });
    }

    // Pagination Mapping
    private static PagedResult<BookingDto> MapToPagedResult(
        PagedResult<Booking> result)
    {
        return new PagedResult<BookingDto>
        {
            Items = result.Items.Select(MapToDto).ToList(),
            PageNumber = result.PageNumber,
            PageSize = result.PageSize,
            TotalCount = result.TotalCount
        };
    }

    // Entity to DTO Mapping
    private static BookingDto MapToDto(Booking booking)
    {
        return new BookingDto
        {
            Id = booking.Id,
            UserId = booking.UserId,
            FullName = $"{booking.User.FirstName} {booking.User.LastName}",
            EventId = booking.EventId,
            EventTitle = booking.Event.Title,
            EventLocation = booking.Event.Location,
            EventDate = booking.Event.EventDate,
            TicketCount = booking.TicketCount,
            TotalPrice = booking.TotalPrice,
            Status = booking.Status.ToString(),
            CreatedAt = booking.CreatedAt
        };
    }
}