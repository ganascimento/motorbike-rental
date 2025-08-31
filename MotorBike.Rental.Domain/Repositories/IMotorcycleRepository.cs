using MotorBike.Rental.Domain.Entities;

namespace MotorBike.Rental.Domain.Repositories;

public interface IMotorcycleRepository
{
    Task<List<MotorcycleEntity>> FilterAsync(string? licensePlate);
    Task<MotorcycleEntity?> GetByIdAsync(string identifier);
    Task<MotorcycleEntity?> GetByIdIncludeAsync(string identifier);
    Task<bool> ExistsAsync(string identifier, string licensePlate);
    Task<bool> IsRented(string identifier);
    Task CreateAsync(MotorcycleEntity entity);
    Task UpdateAsync(MotorcycleEntity entity);
    Task DeleteAsync(MotorcycleEntity entity);
}