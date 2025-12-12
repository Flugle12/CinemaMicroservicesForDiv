using Cinema.API.Data;
using Cinema.API.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<CinemaDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        npgsqlOptions => npgsqlOptions.MigrationsAssembly("Cinema.API")
    )
);

builder.Services.AddScoped<IHallService, HallService>();
builder.Services.AddScoped<ISessionService, SessionService>();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddLogging();

var app = builder.Build();

// Migrate database
// app.MigrateDatabase<CinemaDbContext>((context, serviceProvider) =>
// {
//     var logger = serviceProvider.GetRequiredService<ILogger<Program>>();
//     logger.LogInformation("Seeding cinema database...");

//     if (!context.Halls.Any())
//     {
//         var halls = new[]
//         {
//             new Cinema.API.Models.Hall
//             {
//                 Name = "Зал №1 - VIP",
//                 Capacity = 50,
//                 RowCount = 5,
//                 SeatsPerRow = 10,
//                 Description = "VIP зал с рекляйнерами"
//             },
//             new Cinema.API.Models.Hall
//             {
//                 Name = "Зал №2 - Стандарт",
//                 Capacity = 100,
//                 RowCount = 10,
//                 SeatsPerRow = 10,
//                 Description = "Стандартный зал"
//             }
//         };

//         context.Halls.AddRange(halls);
//         context.SaveChanges();

//         var sessions = new[]
//         {
//             new Cinema.API.Models.CinemaSession
//             {
//                 HallId = 1,
//                 MovieTitle = "Аватар 3",
//                 StartTime = DateTime.UtcNow.AddDays(1).AddHours(18),
//                 EndTime = DateTime.UtcNow.AddDays(1).AddHours(21),
//                 TicketPrice = 500,
//                 Genre = "Sci-Fi",
//                 Description = "Продолжение эпической саги",
//                 AvailableSeats = 50
//             },
//             new Cinema.API.Models.CinemaSession
//             {
//                 HallId = 2,
//                 MovieTitle = "Barbie",
//                 StartTime = DateTime.UtcNow.AddDays(1).AddHours(20),
//                 EndTime = DateTime.UtcNow.AddDays(1).AddHours(22),
//                 TicketPrice = 350,
//                 Genre = "Comedy",
//                 Description = "Весёлое путешествие в Барбиленд",
//                 AvailableSeats = 100
//             }
//         };

//         context.CinemaSessions.AddRange(sessions);
//         context.SaveChanges();
//         logger.LogInformation("Seeding completed");
//     }
// });

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run("http://localhost:5002");