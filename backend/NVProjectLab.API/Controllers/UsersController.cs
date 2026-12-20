using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NVProjectLab.Application.Common.Pagination;
using NVProjectLab.Application.Constants;
using NVProjectLab.Application.DTOs.Users;
using NVProjectLab.Application.Exceptions;
using NVProjectLab.Application.Interfaces.Services;
using System.Security.Claims;

namespace NVProjectLab.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize(Roles = RoleConstants.Admin)]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;

    public UsersController(IUserService userService)
    {
        _userService = userService;
    }

    // Get All Users
    [HttpGet]
    public async Task<ActionResult<PagedResult<UserDto>>> GetAll(
        [FromQuery] UserQueryParameters parameters)
    {
        var result = await _userService
            .GetPagedAsync(parameters);

        return Ok(result);
    }

    // Get User By Id
    [HttpGet("{id:int}")]
    public async Task<ActionResult<UserDto>> GetById(int id)
    {
        var user = await _userService.GetByIdAsync(id);

        return Ok(user);
    }

    // Update User Role
    [HttpPatch("{id:int}/role")]
    public async Task<IActionResult> UpdateRole(
        int id,
        [FromBody] UpdateUserRoleDto dto)
    {
        var currentUserId = GetCurrentUserId();

        await _userService.UpdateRoleAsync(
            id,
            currentUserId,
            dto
        );

        return NoContent();
    }

    // Update User Status
    [HttpPatch("{id:int}/status")]
    public async Task<IActionResult> UpdateStatus(
        int id,
        [FromBody] UpdateUserStatusDto dto)
    {
        var currentUserId = GetCurrentUserId();

        await _userService.UpdateStatusAsync(
            id,
            currentUserId,
            dto
        );

        return NoContent();
    }

    // Get Current Admin Id From JWT
    private int GetCurrentUserId()
    {
        var userId = User.FindFirstValue(
            ClaimTypes.NameIdentifier
        );

        if (!int.TryParse(userId, out var id))
            throw new UnauthorizedException(
                "Invalid user token."
            );

        return id;
    }
}