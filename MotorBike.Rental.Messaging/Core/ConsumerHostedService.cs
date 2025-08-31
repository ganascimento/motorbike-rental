using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;

namespace MotorBike.Rental.Messaging.Core;

public class ConsumerHostedService : BackgroundService
{
    private readonly IEnumerable<BaseConsumer> _consumers;
    private IConnection? _connection;
    private IModel? _channel;
    private readonly MessagingOptions _options;

    public ConsumerHostedService(IOptions<MessagingOptions> options, IEnumerable<BaseConsumer> consumers)
    {
        _options = options.Value;
        _consumers = consumers;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var factory = new ConnectionFactory()
        {
            HostName = _options.HostName,
            UserName = _options.UserName,
            Password = _options.Password
        };

        const int maxRetries = 5;
        int retries = 0;

        while (true)
        {
            try
            {
                _connection = factory.CreateConnection();
                break;
            }
            catch
            {
                retries++;
                if (retries >= maxRetries) throw;
                await Task.Delay(3000);
            }
        }

        _channel = _connection.CreateModel();

        _channel.ExchangeDeclare(exchange: _options.Exchange, type: ExchangeType.Direct, durable: true);

        foreach (var consumer in _consumers)
        {
            consumer.Start(_channel);
        }
    }

    public override void Dispose()
    {
        _channel?.Close();
        _connection?.Close();
        base.Dispose();
    }
}