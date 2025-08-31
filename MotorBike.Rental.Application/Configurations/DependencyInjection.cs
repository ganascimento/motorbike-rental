using MotorBike.Rental.Business.Interfaces;
using MotorBike.Rental.Business.Services;
using MotorBike.Rental.Domain.Repositories;
using MotorBike.Rental.Infra.Repositories;

namespace MotorBike.Rental.Application.Configurations;

public static class DependencyInjection
{
    public static IServiceCollection ConfigureDependencyInjection(this IServiceCollection services)
    {
        services.AddTransient<IDeliveryManRepository, DeliveryManRepository>();
        services.AddTransient<IMotorcycleRepository, MotorcycleRepository>();
        services.AddTransient<IRentalPlanRepository, RentalPlanRepository>();
        services.AddTransient<IRentRepository, RentRepository>();

        services.AddTransient<IDeliveryManService, DeliveryManService>();
        services.AddTransient<IMotorcycleService, MotorcycleService>();
        services.AddTransient<IRentService, RentService>();

        return services;
    }
}