using NVProjectLab.Application.Common.Pagination;
using NVProjectLab.Application.DTOs.Events;
using NVProjectLab.Domain.Entities;

namespace NVProjectLab.Application.Interfaces.Repositories;

public interface IEventRepository
{
    Task<IEnumerable<Event>> GetAllAsync();

    Task<PagedResult<Event>> GetPagedAsync(
        EventQueryParameters parameters,
        bool isAdmin);

    Task<Event?> GetByIdAsync(int id);

    Task<Event> AddAsync(Event entity);

    Task UpdateAsync(Event entity);

    Task DeleteAsync(Event entity);
}