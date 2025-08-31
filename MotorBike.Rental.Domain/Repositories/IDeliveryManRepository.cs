using MotorBike.Rental.Domain.Entities;

namespace MotorBike.Rental.Domain.Repositories;

public interface IDeliveryManRepository
{
    Task<DeliveryManEntity?> GetByIdAsync(string identifier);
    Task<bool> ExistsAsync(string identifier, string cnpj, string cnh);
    Task CreateAsync(DeliveryManEntity entity);
    Task UpdateAsync(DeliveryManEntity entity);
}