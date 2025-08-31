using MotorBike.Rental.Domain.Messaging;
using MotorBike.Rental.Messaging.Consumers;
using MotorBike.Rental.Messaging.Core;
using MotorBike.Rental.Messaging.Publisher;
using RabbitMQ.Client;

namespace MotorBike.Rental.Application.Configurations;

public static class MessagingConfig
{
    public static IServiceCollection ConfigMessaging(this IServiceCollection services, IConfiguration configuration)
    {
        var messagingConfigSection = configuration.GetSection("RabbitMQ");
        services.Configure<MessagingOptions>(messagingConfigSection);

        var messagingConfig = messagingConfigSection.Get<MessagingOptions>();

        services.AddSingleton<IConnection>(sp =>
        {
            var factory = new ConnectionFactory
            {
                HostName = messagingConfig?.HostName ?? throw new KeyNotFoundException("HostName not found!"),
                UserName = messagingConfig?.UserName ?? throw new KeyNotFoundException("UserName not found!"),
                Password = messagingConfig?.Password ?? throw new KeyNotFoundException("Password not found!"),
            };
            return factory.CreateConnection();
        });

        services.AddSingleton<IMessagePublish, MessagePublish>();
        services.AddSingleton<BaseConsumer, CreateMotorcycleConsumer>();
        services.AddSingleton<BaseConsumer, NotifyMotorcycleConsumer>();
        services.AddHostedService<ConsumerHostedService>();

        return services;
    }
}