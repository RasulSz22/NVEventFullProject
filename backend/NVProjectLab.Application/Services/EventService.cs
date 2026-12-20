using FluentValidation;
using NVProjectLab.Application.Common.Pagination;
using NVProjectLab.Application.DTOs.Events;
using NVProjectLab.Application.Exceptions;
using NVProjectLab.Application.Interfaces.Repositories;
using NVProjectLab.Application.Interfaces.Services;
using NVProjectLab.Domain.Entities;

namespace NVProjectLab.Application.Services;

public class EventService : IEventService
{
    private readonly IEventRepository _eventRepository;
    private readonly IBookingRepository _bookingRepository;
    private readonly IValidator<EventQueryParameters> _queryValidator;

    public EventService(
        IEventRepository eventRepository,
        IBookingRepository bookingRepository,
        IValidator<EventQueryParameters> queryValidator)
    {
        _eventRepository = eventRepository;
        _bookingRepository = bookingRepository;
        _queryValidator = queryValidator;
    }

    public async Task<IEnumerable<EventDto>> GetAllAsync()
    {
        var events = await _eventRepository.GetAllAsync();

        return events
            .Where(e => e.IsActive)
            .Select(MapToDto)
            .ToList();
    }

    public async Task<PagedResult<EventDto>> GetPagedAsync(
        EventQueryParameters parameters,
        bool isAdmin)
    {
        await _queryValidator.ValidateAndThrowAsync(parameters);

        var result = await _eventRepository
            .GetPagedAsync(parameters, isAdmin);

        return new PagedResult<EventDto>
        {
            Items = result.Items.Select(MapToDto).ToList(),
            PageNumber = result.PageNumber,
            PageSize = result.PageSize,
            TotalCount = result.TotalCount
        };
    }

    public async Task<EventDto?> GetByIdAsync(
        int id, bool isAdmin = false)
    {
        var entity = await _eventRepository.GetByIdAsync(id);

        if (entity is null)
            throw new NotFoundException("Event not found.");

        if (!entity.IsActive && !isAdmin)
            throw new NotFoundException("Event not found.");

        return MapToDto(entity);
    }

    public async Task<EventDto> CreateAsync(CreateEventDto dto)
    {
        var eventDate = ValidateEventDate(dto.EventDate);

        var entity = new Event
        {
            Title = dto.Title.Trim(),
            Description = dto.Description.Trim(),
            EventDate = eventDate,
            Location = dto.Location.Trim(),
            Capacity = dto.Capacity!.Value,
            Price = dto.Price!.Value
        };

        var createdEvent = await _eventRepository.AddAsync(entity);

        return MapToDto(createdEvent);
    }

    public async Task<bool> UpdateAsync(int id, UpdateEventDto dto)
    {
        var entity = await _eventRepository.GetByIdAsync(id);

        if (entity is null)
            throw new NotFoundException("Event not found.");

        var eventDate = ValidateEventDate(dto.EventDate);

        var reservedTickets = await _bookingRepository
            .GetReservedTicketCountAsync(id);

        if (dto.Capacity!.Value < reservedTickets)
            throw new BusinessException(
                "Capacity cannot be less than reserved tickets."
            );

        entity.Title = dto.Title.Trim();
        entity.Description = dto.Description.Trim();
        entity.EventDate = eventDate;
        entity.Location = dto.Location.Trim();
        entity.Capacity = dto.Capacity.Value;
        entity.Price = dto.Price!.Value;
        entity.IsActive = dto.IsActive!.Value;

        await _eventRepository.UpdateAsync(entity);

        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var entity = await _eventRepository.GetByIdAsync(id);

        if (entity is null)
            throw new NotFoundException("Event not found.");

        var hasBookings = await _bookingRepository
            .HasBookingsAsync(id);

        if (hasBookings)
            throw new BusinessException(
                "Cannot delete an event with existing bookings."
            );

        await _eventRepository.DeleteAsync(entity);

        return true;
    }

    private static DateTime ValidateEventDate(DateTime? eventDate)
    {
        if (eventDate is null || eventDate.Value <= DateTime.UtcNow)
            throw new BusinessException(
                "Event date must be in the future."
            );

        return eventDate.Value;
    }

    private static EventDto MapToDto(Event entity)
    {
        return new EventDto
        {
            Id = entity.Id,
            Title = entity.Title,
            Description = entity.Description,
            EventDate = entity.EventDate,
            Location = entity.Location,
            Capacity = entity.Capacity,
            Price = entity.Price,
            IsActive = entity.IsActive,
            CreatedAt = entity.CreatedAt
        };
    }
}