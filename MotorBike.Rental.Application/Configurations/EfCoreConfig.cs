using Microsoft.EntityFrameworkCore;
using MotorBike.Rental.Infra.Contexts;

namespace MotorBike.Rental.Application.Configurations;

public static class EfCoreConfig
{
    public static IServiceCollection ConfigEfCore(this IServiceCollection services, IConfiguration configuration)
    {
        var connetionString = configuration.GetConnectionString("DefaultConnection") ?? throw new KeyNotFoundException("ConnectionString not found!");

        services.AddDbContext<DataContext>(
            options => options.UseNpgsql(
                connetionString
            )
        );

        return services;
    }
}