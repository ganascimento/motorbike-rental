using MotorBike.Rental.Business.Contracts.Motorcycle;

namespace MotorBike.Rental.Business.Interfaces;

public interface IMotorcycleService
{
    Task<List<MotorcycleResultDto>> FilterAsync(string? licensePlate);
    Task<MotorcycleResultDto?> GetByIdAsync(string id);
    Task CreateAsync(CreateMotorcycleDto dto);
    Task UpdateAsync(string identifier, UpdateMotorcycleDto dto);
    Task DeleteAsync(string id);
}