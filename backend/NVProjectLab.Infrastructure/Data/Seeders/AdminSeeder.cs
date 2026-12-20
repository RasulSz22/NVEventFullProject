using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using NVProjectLab.Application.Interfaces.Services;
using NVProjectLab.Domain.Entities;
using NVProjectLab.Domain.Enums;
using NVProjectLab.Infrastructure.Settings;

namespace NVProjectLab.Infrastructure.Data.Seeders;

public class AdminSeeder
{
    private readonly AppDbContext _context;
    private readonly IPasswordService _passwordService;
    private readonly AdminSettings _adminSettings;

    public AdminSeeder(
        AppDbContext context,
        IPasswordService passwordService,
        IOptions<AdminSettings> adminSettings)
    {
        _context = context;
        _passwordService = passwordService;
        _adminSettings = adminSettings.Value;
    }

    public async Task SeedAsync()
    {
        var adminExists = await _context.Users
            .AnyAsync(u => u.Role == UserRole.Admin);

        if (adminExists)
            return;

        if (string.IsNullOrWhiteSpace(_adminSettings.Email) ||
            string.IsNullOrWhiteSpace(_adminSettings.Password) ||
            _adminSettings.Password.Length < 12)
        {
            throw new InvalidOperationException(
                "Valid admin credentials are required."
            );
        }

        var email = _adminSettings.Email
            .Trim()
            .ToLowerInvariant();

        var emailExists = await _context.Users
            .AnyAsync(u => u.Email == email);

        if (emailExists)
            throw new InvalidOperationException(
                "Admin email is already registered."
            );

        var admin = new User
        {
            FirstName = _adminSettings.FirstName.Trim(),
            LastName = _adminSettings.LastName.Trim(),
            Email = email,
            Role = UserRole.Admin,
            IsActive = true
        };

        admin.PasswordHash = _passwordService
            .HashPassword(admin, _adminSettings.Password);

        await _context.Users.AddAsync(admin);

        await _context.SaveChangesAsync();
    }
}