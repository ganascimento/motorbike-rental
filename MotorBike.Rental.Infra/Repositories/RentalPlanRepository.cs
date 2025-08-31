using Microsoft.EntityFrameworkCore;
using MotorBike.Rental.Domain.Entities;
using MotorBike.Rental.Domain.Repositories;
using MotorBike.Rental.Infra.Contexts;

namespace MotorBike.Rental.Infra.Repositories;

public class RentalPlanRepository : IRentalPlanRepository
{
    private DbSet<RentalPlanEntity> _dataset;

    public RentalPlanRepository(DataContext context)
    {
        _dataset = context.Set<RentalPlanEntity>();
    }

    public Task<RentalPlanEntity?> GetByDayAsync(int day)
    {
        return _dataset
            .Where(c => c.Days == day && c.DateDeleted == null)
            .FirstOrDefaultAsync();
    }
}