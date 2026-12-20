using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using NVProjectLab.Application.Interfaces.Services;
using NVProjectLab.Application.Services;
using NVProjectLab.Application.Validators.Bookings;

namespace NVProjectLab.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(
        this IServiceCollection services)
    {
        // Services
        services.AddScoped<INoteService, NoteService>();
        services.AddScoped<IEventService, EventService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IBookingService, BookingService>();
        services.AddScoped<IUserService, UserService>();

        // Validators
        services.AddValidatorsFromAssemblyContaining<
            CreateBookingDtoValidator>();

        return services;
    }
}