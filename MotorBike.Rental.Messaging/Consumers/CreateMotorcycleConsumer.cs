using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using MotorBike.Rental.Domain.Entities;
using MotorBike.Rental.Domain.Repositories;
using MotorBike.Rental.Messaging.Core;

namespace MotorBike.Rental.Messaging.Consumers;

public class CreateMotorcycleConsumer : BaseConsumer
{
    private readonly IServiceProvider _serviceProvider;

    public CreateMotorcycleConsumer(IOptions<MessagingOptions> options, IServiceProvider serviceProvider)
        : base(options, "queue.create-motorcycle", "delivery.created")
    {
        _serviceProvider = serviceProvider;
    }

    protected override async Task HandleMessage(string message)
    {
        using var scope = _serviceProvider.CreateScope();
        var repository = scope.ServiceProvider.GetRequiredService<IMotorcycleRepository>();

        var entity = JsonSerializer.Deserialize<MotorcycleEntity>(message);
        if (entity == null)
            throw new InvalidOperationException("Not found!");

        var exists = await repository.ExistsAsync(entity.Identifier, entity.LicensePlate);
        if (exists)
            throw new KeyNotFoundException("Dados inválidos");

        await repository.CreateAsync(entity);
    }
}