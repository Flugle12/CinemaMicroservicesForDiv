using System;
using System.Data.Common;
using Microsoft.EntityFrameworkCore;

namespace Customer.API;

public static class MigrationManager
{
    public static WebApplication MigrateDatabase<TContext>(
        this WebApplication app,
        Action<TContext, IServiceProvider> seeder)
        where TContext : DbContext
    {
        using var scope = app.Services.CreateScope();
        var services = scope.ServiceProvider;

        var context = services.GetRequiredService<TContext>();

        // Применяем миграции
        context.Database.Migrate();

        // Вызываем логику заполнения данными
        seeder(context, services);

        return app;
    }
}