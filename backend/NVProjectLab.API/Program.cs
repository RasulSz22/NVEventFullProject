using Microsoft.EntityFrameworkCore;
using NVProjectLab.Infrastructure.Data;
using NVProjectLab.API.ExceptionHandlers;
using NVProjectLab.API.Extensions;
using NVProjectLab.Application;
using NVProjectLab.Infrastructure;
using NVProjectLab.Infrastructure.Data.Seeders;
using NVProjectLab.Infrastructure.Settings;


var builder = WebApplication.CreateBuilder(args);

// Controllers
builder.Services.AddControllers();

// Swagger
builder.Services.AddSwaggerConfiguration();

// Dependency Injection
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

// Authentication
builder.Services.AddJwtAuthentication(builder.Configuration);

// Exception Handling
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

builder.Services.Configure<AdminSettings>(
    builder.Configuration.GetSection("AdminSettings")
);

var app = builder.Build();

// Global Exception Handling
app.UseExceptionHandler();

// Swagger
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint(
            "/openapi/v1.json",
            "NVProjectLab API v1"
        );

        options.DocumentTitle = "NVProjectLab API";
    });
}

// Middleware Pipeline
app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    if (app.Environment.IsDevelopment() &&
        app.Configuration.GetValue<bool>("Database:ApplyMigrations"))
    {
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await db.Database.MigrateAsync();
    }

    var adminSeeder = scope.ServiceProvider
        .GetRequiredService<AdminSeeder>();

    await adminSeeder.SeedAsync();
}

app.Run();