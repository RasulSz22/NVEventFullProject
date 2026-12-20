using FluentValidation;
using NVProjectLab.Application.Common.Pagination;
using NVProjectLab.Application.DTOs.Users;
using NVProjectLab.Application.Exceptions;
using NVProjectLab.Application.Interfaces.Repositories;
using NVProjectLab.Application.Interfaces.Services;
using NVProjectLab.Domain.Entities;
using NVProjectLab.Domain.Enums;

namespace NVProjectLab.Application.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly ITransactionService _transactionService;
    private readonly IValidator<UserQueryParameters> _queryValidator;
    private readonly IValidator<UpdateUserRoleDto> _roleValidator;

    public UserService(
        IUserRepository userRepository,
        ITransactionService transactionService,
        IValidator<UserQueryParameters> queryValidator,
        IValidator<UpdateUserRoleDto> roleValidator)
    {
        _userRepository = userRepository;
        _transactionService = transactionService;
        _queryValidator = queryValidator;
        _roleValidator = roleValidator;
    }

    // Get Paged Users
    public async Task<PagedResult<UserDto>> GetPagedAsync(
        UserQueryParameters parameters)
    {
        await _queryValidator.ValidateAndThrowAsync(parameters);

        var result = await _userRepository
            .GetPagedAsync(parameters);

        return new PagedResult<UserDto>
        {
            Items = result.Items.Select(MapToDto).ToList(),
            PageNumber = result.PageNumber,
            PageSize = result.PageSize,
            TotalCount = result.TotalCount
        };
    }

    // Get User By Id
    public async Task<UserDto> GetByIdAsync(int id)
    {
        var user = await _userRepository.GetByIdAsync(id);

        if (user is null)
            throw new NotFoundException("User not found.");

        return MapToDto(user);
    }

    // Update User Role
    public async Task UpdateRoleAsync(
        int id,
        int currentUserId,
        UpdateUserRoleDto dto)
    {
        await _roleValidator.ValidateAndThrowAsync(dto);

        await _transactionService.ExecuteAsync(async () =>
        {
            await EnsureActiveAdminAsync(currentUserId);

            if (id == currentUserId)
                throw new BusinessException(
                    "You cannot change your own role."
                );

            var user = await _userRepository.GetByIdAsync(id);

            if (user is null)
                throw new NotFoundException("User not found.");

            if (user.Role == dto.Role)
                throw new BusinessException(
                    "User already has this role."
                );

            if (user.Role == UserRole.Admin &&
                user.IsActive &&
                dto.Role != UserRole.Admin)
            {
                await EnsureAdminRemainsAsync();
            }

            user.Role = dto.Role;

            await _userRepository.UpdateAsync(user);

            return true;
        });
    }

    // Update User Status
    public async Task UpdateStatusAsync(
        int id,
        int currentUserId,
        UpdateUserStatusDto dto)
    {
        if (!dto.IsActive.HasValue)
            throw new BusinessException(
                "User status is required."
            );

        await _transactionService.ExecuteAsync(async () =>
        {
            await EnsureActiveAdminAsync(currentUserId);

            if (id == currentUserId)
                throw new BusinessException(
                    "You cannot change your own account status."
                );

            var user = await _userRepository.GetByIdAsync(id);

            if (user is null)
                throw new NotFoundException("User not found.");

            if (user.IsActive == dto.IsActive.Value)
                throw new BusinessException(
                    "User already has this status."
                );

            if (user.Role == UserRole.Admin &&
                !dto.IsActive.Value)
            {
                await EnsureAdminRemainsAsync();
            }

            user.IsActive = dto.IsActive.Value;

            await _userRepository.UpdateAsync(user);

            return true;
        });
    }

    // Check Current Admin
    private async Task EnsureActiveAdminAsync(int currentUserId)
    {
        var admin = await _userRepository
            .GetByIdAsync(currentUserId);

        if (admin is null ||
            !admin.IsActive ||
            admin.Role != UserRole.Admin)
        {
            throw new UnauthorizedException(
                "Administrator access is no longer valid."
            );
        }
    }

    // Protect Last Active Admin
    private async Task EnsureAdminRemainsAsync()
    {
        var adminCount = await _userRepository
            .GetActiveAdminCountAsync();

        if (adminCount <= 1)
            throw new BusinessException(
                "At least one active administrator is required."
            );
    }

    // Entity to DTO Mapping
    private static UserDto MapToDto(User user)
    {
        return new UserDto
        {
            Id = user.Id,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email,
            Role = user.Role.ToString(),
            IsActive = user.IsActive,
            CreatedAt = user.CreatedAt
        };
    }
}