using MotorBike.Rental.Domain.Entities;

namespace MotorBike.Rental.Domain.Repositories;

public interface IRentalPlanRepository
{
    Task<RentalPlanEntity?> GetByDayAsync(int day);
}