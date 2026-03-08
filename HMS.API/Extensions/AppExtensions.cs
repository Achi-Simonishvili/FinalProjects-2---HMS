using HMS.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace HMS.API.Extensions
{
    public static class AppExtensions
    {
        public static void UseDbAutoUpdate(this WebApplication app)
        {
            try
            {
                using var scope = app.Services.CreateScope();
                var db = scope.ServiceProvider
                    .GetRequiredService<AppDbContext>();
                db.Database.Migrate();
                Log.Information("Database migrated successfully.");
            }
            catch (Exception ex)
            {
                Log.Error("Migration failed: {Message}", ex.Message);
            }
        }
    }
}
