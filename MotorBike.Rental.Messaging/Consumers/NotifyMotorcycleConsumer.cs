using System.Text.Json;
using Microsoft.Extensions.Options;
using MotorBike.Rental.Domain.Entities;
using MotorBike.Rental.Messaging.Core;

namespace MotorBike.Rental.Messaging.Consumers;

public class NotifyMotorcycleConsumer : BaseConsumer
{
    public NotifyMotorcycleConsumer(IOptions<MessagingOptions> options)
        : base(options, "queue.notify-motorcycle", "delivery.created")
    {
    }

    protected override async Task HandleMessage(string message)
    {
        var entity = JsonSerializer.Deserialize<MotorcycleEntity>(message);
        if (entity == null)
            throw new InvalidOperationException("Not found!");

        if (entity.Year == 2024)
        {
            await Task.Run(() => Console.WriteLine("Moto 2024"));
        }
    }
}