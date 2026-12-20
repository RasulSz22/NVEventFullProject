using NVProjectLab.Application.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NVProjectLab.Application.DTOs.Auth;
using NVProjectLab.Application.Interfaces.Repositories;
using NVProjectLab.Application.Interfaces.Services;
using NVProjectLab.Domain.Entities;
using NVProjectLab.Domain.Enums;

namespace NVProjectLab.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordService _passwordService;
    private readonly ITokenService _tokenService;

    public AuthService(
        IUserRepository userRepository,
        IPasswordService passwordService,
        ITokenService tokenService)
    {
        _userRepository = userRepository;
        _passwordService = passwordService;
        _tokenService = tokenService;
    }

    public async Task<AuthResponseDto> RegisterAsync(RegisterDto dto)
    {
        var email = dto.Email.Trim().ToLowerInvariant();

        var emailExists = await _userRepository
            .EmailExistsAsync(email);

        if (emailExists)
            throw new BusinessException(
                "Email already exists."
            );

        var user = new User
        {
            FirstName = dto.FirstName.Trim(),
            LastName = dto.LastName.Trim(),
            Email = email,
            Role = UserRole.User,
            IsActive = true
        };

        user.PasswordHash = _passwordService
            .HashPassword(user, dto.Password);

        var createdUser = await _userRepository.AddAsync(user);

        return CreateAuthResponse(createdUser);
    }

    public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
    {
        var email = dto.Email.Trim().ToLowerInvariant();

        var user = await _userRepository.GetByEmailAsync(email);

        if (user is null || !user.IsActive)
            throw new UnauthorizedException(
                "Invalid email or password."
            );

        var isPasswordValid = _passwordService
            .VerifyPassword(user, dto.Password);

        if (!isPasswordValid)
            throw new UnauthorizedException(
                "Invalid email or password."
            );

        return CreateAuthResponse(user);
    }

    private AuthResponseDto CreateAuthResponse(User user)
    {
        var (token, expiresAt) = _tokenService.GenerateToken(user);

        return new AuthResponseDto
        {
            Id = user.Id,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email,
            Role = user.Role.ToString(),
            Token = token,
            ExpiresAt = expiresAt
        };
    }
}