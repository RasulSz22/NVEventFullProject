using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NVProjectLab.Application.Common.Pagination;
using NVProjectLab.Application.Constants;
using NVProjectLab.Application.DTOs.Bookings;
using NVProjectLab.Application.Exceptions;
using NVProjectLab.Application.Interfaces.Services;
using System.Security.Claims;

namespace NVProjectLab.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class BookingsController : ControllerBase
{
    private readonly IBookingService _bookingService;

    public BookingsController(IBookingService bookingService)
    {
        _bookingService = bookingService;
    }

    // Get All Bookings - Admin
    [Authorize(Roles = RoleConstants.Admin)]
    [HttpGet]
    public async Task<ActionResult<PagedResult<BookingDto>>> GetAll(
        [FromQuery] BookingQueryParameters parameters)
    {
        var result = await _bookingService
            .GetPagedAsync(parameters);

        return Ok(result);
    }

    // Get Booking By Id
    [HttpGet("{id:int}")]
    public async Task<ActionResult<BookingDto>> GetById(int id)
    {
        var userId = GetCurrentUserId();

        var isAdmin = User.IsInRole(RoleConstants.Admin);

        var booking = await _bookingService
            .GetByIdAsync(id, userId, isAdmin);

        if (booking is null)
            throw new NotFoundException("Booking not found.");

        return Ok(booking);
    }

    // Get My Bookings
    [HttpGet("my-bookings")]
    public async Task<ActionResult<PagedResult<BookingDto>>> GetMyBookings(
        [FromQuery] BookingQueryParameters parameters)
    {
        var userId = GetCurrentUserId();

        var result = await _bookingService
            .GetMyPagedBookingsAsync(userId, parameters);

        return Ok(result);
    }

    // Create Booking
    [HttpPost]
    public async Task<ActionResult<BookingDto>> Create(
        [FromBody] CreateBookingDto dto)
    {
        var userId = GetCurrentUserId();

        var booking = await _bookingService
            .CreateAsync(userId, dto);

        return CreatedAtAction(
            nameof(GetById),
            new { id = booking.Id },
            booking
        );
    }

    // Cancel Booking
    [HttpPatch("{id:int}/cancel")]
    public async Task<IActionResult> Cancel(int id)
    {
        var userId = GetCurrentUserId();

        await _bookingService.CancelAsync(id, userId);

        return NoContent();
    }

    // Update Booking Status - Admin
    [Authorize(Roles = RoleConstants.Admin)]
    [HttpPatch("{id:int}/status")]
    public async Task<IActionResult> UpdateStatus(
        int id,
        [FromBody] UpdateBookingStatusDto dto)
    {
        await _bookingService.UpdateStatusAsync(id, dto);

        return NoContent();
    }

    // Get Current User Id From JWT
    private int GetCurrentUserId()
    {
        var userId = User.FindFirstValue(
            ClaimTypes.NameIdentifier
        );

        if (!int.TryParse(userId, out var id))
            throw new UnauthorizedException("Invalid user token.");

        return id;
    }
}