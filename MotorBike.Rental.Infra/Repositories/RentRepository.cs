using Microsoft.EntityFrameworkCore;
using MotorBike.Rental.Domain.Entities;
using MotorBike.Rental.Domain.Repositories;
using MotorBike.Rental.Infra.Contexts;

namespace MotorBike.Rental.Infra.Repositories;

public class RentRepository : IRentRepository
{
    private DbSet<RentEntity> _dataset;
    private DataContext _context;

    public RentRepository(DataContext context)
    {
        _dataset = context.Set<RentEntity>();
        _context = context;
    }

    public Task<List<RentEntity>> GetAllAsync()
    {
        return _dataset
            .Include(c => c.DeliveryMan)
            .Include(c => c.Motorcycle)
            .Include(c => c.RentalPlan)
            .Where(c => c.DateDeleted == null)
            .ToListAsync();
    }

    public Task<RentEntity?> GetByIdAsync(Guid id)
    {
        return _dataset
            .Include(c => c.DeliveryMan)
            .Include(c => c.Motorcycle)
            .Include(c => c.RentalPlan)
            .Where(c => c.Id == id && c.DateDeleted == null)
            .FirstOrDefaultAsync();
    }

    public async Task CreateAsync(RentEntity entity)
    {
        await _dataset.AddAsync(entity);
        await _context.SaveChangesAsync();
    }

    public Task UpdateAsync(RentEntity entity)
    {
        entity.DateUpdated = DateTime.UtcNow;
        _context.Update(entity).State = EntityState.Modified;
        return _context.SaveChangesAsync();
    }
}