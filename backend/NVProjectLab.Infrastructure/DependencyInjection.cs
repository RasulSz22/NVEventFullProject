using Microsoft.AspNetCore.Identity;
using NVProjectLab.Application.Interfaces.Services;
using NVProjectLab.Domain.Entities;
using NVProjectLab.Infrastructure.Authentication;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using NVProjectLab.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using NVProjectLab.Application.Interfaces.Repositories;
using NVProjectLab.Infrastructure.Repositories;
using NVProjectLab.Infrastructure.Data.Seeders;

namespace NVProjectLab.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {

        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException(
                    "DefaultConnection is missing."
                )
            ));
        services.AddSingleton<INoteRepository, InMemoryNoteRepository>();
        services.AddScoped<IEventRepository, EventRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IBookingRepository, BookingRepository>();

        services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
        services.AddScoped<IPasswordService, PasswordService>();
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<ITransactionService, TransactionService>();

        services.AddScoped<AdminSeeder>();
        return services;
    }
}


