using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using NVProjectLab.Application.Interfaces.Repositories;
using NVProjectLab.Infrastructure.Settings;
using System.Security.Claims;

namespace NVProjectLab.API.Extensions;

public static class AuthenticationExtensions
{
    public static IServiceCollection AddJwtAuthentication(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var jwtSection = configuration.GetSection("JwtSettings");

        services.Configure<JwtSettings>(jwtSection);

        var jwtSettings = jwtSection.Get<JwtSettings>()
            ?? throw new InvalidOperationException(
                "JWT settings are missing."
            );

        if (string.IsNullOrWhiteSpace(jwtSettings.SecretKey))
            throw new InvalidOperationException(
                "JWT SecretKey is missing."
            );

        var key = new SymmetricSecurityKey(
            Convert.FromBase64String(jwtSettings.SecretKey)
        );

        services.AddAuthentication(
            JwtBearerDefaults.AuthenticationScheme
        )
        .AddJwtBearer(options =>
        {
            options.MapInboundClaims = false;

            options.TokenValidationParameters =
                new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,

                    ValidIssuer = jwtSettings.Issuer,
                    ValidAudience = jwtSettings.Audience,

                    IssuerSigningKey = key,

                    ValidAlgorithms = new[]
                    {
                        SecurityAlgorithms.HmacSha256
                    },

                    NameClaimType = ClaimTypes.Name,
                    RoleClaimType = ClaimTypes.Role,

                    ClockSkew = TimeSpan.Zero
                };

            // Additional Token Validation
            options.Events = new JwtBearerEvents
            {
                OnTokenValidated = async context =>
                {
                    var userRepository = context.HttpContext
                        .RequestServices
                        .GetRequiredService<IUserRepository>();

                    var userIdClaim = context.Principal?
                        .FindFirstValue(ClaimTypes.NameIdentifier);

                    var roleClaim = context.Principal?
                        .FindFirstValue(ClaimTypes.Role);

                    if (!int.TryParse(userIdClaim, out var userId))
                    {
                        context.Fail("Invalid user ID.");
                        return;
                    }

                    var user = await userRepository
                        .GetByIdAsync(userId);

                    if (user is null)
                    {
                        context.Fail("User not found.");
                        return;
                    }

                    if (!user.IsActive)
                    {
                        context.Fail("User account is inactive.");
                        return;
                    }

                    if (user.Role.ToString() != roleClaim)
                    {
                        context.Fail("User role has changed.");
                        return;
                    }
                }
            };
        });

        services.AddAuthorization();

        return services;
    }
}