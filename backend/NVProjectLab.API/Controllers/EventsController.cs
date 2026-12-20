using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NVProjectLab.Application.Common.Pagination;
using NVProjectLab.Application.Constants;
using NVProjectLab.Application.DTOs.Events;
using NVProjectLab.Application.Interfaces.Services;

namespace NVProjectLab.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class EventsController : ControllerBase
{
    private readonly IEventService _eventService;

    public EventsController(IEventService eventService)
    {
        _eventService = eventService;
    }

    [AllowAnonymous]
    [HttpGet]
    public async Task<ActionResult<PagedResult<EventDto>>> GetAll(
        [FromQuery] EventQueryParameters parameters)
    {
        var isAdmin = User.IsInRole(RoleConstants.Admin);

        var result = await _eventService
            .GetPagedAsync(parameters, isAdmin);

        return Ok(result);
    }

    [AllowAnonymous]
    [HttpGet("{id:int}")]
    public async Task<ActionResult<EventDto>> GetById(int id)
    {
        var isAdmin = User.IsInRole(RoleConstants.Admin);

        var result = await _eventService
            .GetByIdAsync(id, isAdmin);

        return Ok(result);
    }

    [Authorize(Roles = RoleConstants.Admin)]
    [HttpPost]
    public async Task<ActionResult<EventDto>> Create(
        [FromBody] CreateEventDto dto)
    {
        var result = await _eventService.CreateAsync(dto);

        return CreatedAtAction(
            nameof(GetById),
            new { id = result.Id },
            result
        );
    }

    [Authorize(Roles = RoleConstants.Admin)]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id,
        [FromBody] UpdateEventDto dto)
    {
        await _eventService.UpdateAsync(id, dto);

        return NoContent();
    }

    [Authorize(Roles = RoleConstants.Admin)]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _eventService.DeleteAsync(id);

        return NoContent();
    }
}