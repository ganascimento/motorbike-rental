using MotorBike.Rental.Domain.Entities;

namespace MotorBike.Rental.Domain.Repositories;

public interface IRentRepository
{
    Task<List<RentEntity>> GetAllAsync();
    Task<RentEntity?> GetByIdAsync(Guid id);
    Task CreateAsync(RentEntity entity);
    Task UpdateAsync(RentEntity entity);
}