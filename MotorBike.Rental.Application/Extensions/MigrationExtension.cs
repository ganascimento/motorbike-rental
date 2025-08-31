using Microsoft.EntityFrameworkCore;
using MotorBike.Rental.Infra.Contexts;

namespace MotorBike.Rental.Application.Extensions;

public static class MigrationExtensions
{
    public static void ExecuteMigration(this IApplicationBuilder app)
    {
        using (var scope = app.ApplicationServices.CreateScope())
        {
            var services = scope.ServiceProvider;

            using (var context = services.GetRequiredService<DataContext>())
            {
                if (context.Database.GetPendingMigrations().Any())
                {
                    context.Database.Migrate();
                }
            }
        }
    }
}