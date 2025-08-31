using MotorBike.Rental.Domain.Entities;

namespace MotorBike.Rental.Domain.Messaging;

public interface IMessagePublish
{
    Task CreateMotorcycleAsync(MotorcycleEntity entity);
}