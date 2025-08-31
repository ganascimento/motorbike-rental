using System.Text;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace MotorBike.Rental.Messaging.Core;

public abstract class BaseConsumer
{
    private readonly MessagingOptions _options;
    private readonly string _queueName;
    private readonly string _routingKey;

    protected BaseConsumer(IOptions<MessagingOptions> options, string queueName, string routingKey)
    {
        _options = options.Value;
        _queueName = queueName;
        _routingKey = routingKey;
    }

    public void Start(IModel channel)
    {
        channel.QueueDeclare(queue: _queueName,
                             durable: true,
                             exclusive: false,
                             autoDelete: false);

        channel.QueueBind(queue: _queueName,
                          exchange: _options.Exchange,
                          routingKey: _routingKey);

        var consumer = new EventingBasicConsumer(channel);
        consumer.Received += async (model, ea) =>
        {
            var message = Encoding.UTF8.GetString(ea.Body.ToArray());
            await HandleMessage(message);
            channel.BasicAck(ea.DeliveryTag, false);
        };

        channel.BasicConsume(_queueName, autoAck: false, consumer);
    }

    protected abstract Task HandleMessage(string message);
}