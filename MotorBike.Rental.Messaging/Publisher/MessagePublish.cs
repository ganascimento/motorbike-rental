using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Options;
using MotorBike.Rental.Domain.Entities;
using MotorBike.Rental.Domain.Messaging;
using MotorBike.Rental.Messaging.Core;
using RabbitMQ.Client;

namespace MotorBike.Rental.Messaging.Publisher;

public class MessagePublish : IMessagePublish, IDisposable
{
    private readonly MessagingOptions _options;
    private readonly IModel _channel;

    public MessagePublish(IOptions<MessagingOptions> options, IConnection connection)
    {
        _options = options.Value;
        _channel = connection.CreateModel();
        _channel.ExchangeDeclare(exchange: _options.Exchange, type: "direct", durable: true);
    }

    public async Task CreateMotorcycleAsync(MotorcycleEntity entity)
    {
        var body = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(entity));

        await Task.Run(() =>
        {
            _channel.BasicPublish(
                exchange: _options.Exchange,
                routingKey: "delivery.created",
                basicProperties: null,
                body: body
            );
        });
    }

    public void Dispose()
    {
        _channel.Close();
    }
}