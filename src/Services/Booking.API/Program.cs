using Booking.API.Data;
using Booking.API.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<BookingDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        npgsqlOptions => npgsqlOptions.MigrationsAssembly("Booking.API")
    )
);

builder.Services.AddScoped<IBookingService, BookingService>();
builder.Services.AddScoped<IExternalServiceClient, ExternalServiceClient>();
builder.Services.AddHttpClient<IExternalServiceClient, ExternalServiceClient>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddLogging();

var app = builder.Build();

// app.MigrateDatabase<BookingDbContext>((context, serviceProvider) =>
// {
//     var logger = serviceProvider.GetRequiredService<ILogger<Program>>();
//     logger.LogInformation("Seeding booking database...");
//     // Seed data if needed
// });

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run("http://localhost:5003");