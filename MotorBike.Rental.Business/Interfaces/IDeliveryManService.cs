using MotorBike.Rental.Business.Contracts.DeliveryMan;

namespace MotorBike.Rental.Business.Interfaces;

public interface IDeliveryManService
{
    Task CreateAsync(CreateDeliveryManDto dto);
    Task UpdateImageAsync(string identifier, UpdateImageDeliveryManDto dto);
}