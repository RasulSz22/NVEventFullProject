using NVProjectLab.Application.Common.Pagination;
using NVProjectLab.Application.DTOs.Events;

namespace NVProjectLab.Application.Interfaces.Services;

public interface IEventService
{
    Task<IEnumerable<EventDto>> GetAllAsync();

    Task<PagedResult<EventDto>> GetPagedAsync(
        EventQueryParameters parameters,
        bool isAdmin);

    Task<EventDto?> GetByIdAsync(int id, bool isAdmin = false);

    Task<EventDto> CreateAsync(CreateEventDto dto);

    Task<bool> UpdateAsync(int id, UpdateEventDto dto);

    Task<bool> DeleteAsync(int id);
}