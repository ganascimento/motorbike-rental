using Microsoft.EntityFrameworkCore;
using MotorBike.Rental.Domain.Entities;
using MotorBike.Rental.Domain.Repositories;
using MotorBike.Rental.Infra.Contexts;

namespace MotorBike.Rental.Infra.Repositories;

public class MotorcycleRepository : IMotorcycleRepository
{
    private DbSet<MotorcycleEntity> _dataset;
    private DataContext _context;

    public MotorcycleRepository(DataContext context)
    {
        _dataset = context.Set<MotorcycleEntity>();
        _context = context;
    }

    public Task<List<MotorcycleEntity>> FilterAsync(string? licensePlate)
    {
        var query = _dataset.Where(c => c.DateDeleted == null);
        if (!string.IsNullOrEmpty(licensePlate))
            query = query.Where(c => c.LicensePlate.Contains(licensePlate));

        return query.ToListAsync();
    }

    public Task<MotorcycleEntity?> GetByIdAsync(string identifier)
    {
        return _dataset
            .Where(c => c.Identifier == identifier && c.DateDeleted == null)
            .FirstOrDefaultAsync();
    }

    public Task<MotorcycleEntity?> GetByIdIncludeAsync(string identifier)
    {
        return _dataset
            .Include(c => c.Rents)
            .Where(c => c.Identifier == identifier && c.DateDeleted == null)
            .FirstOrDefaultAsync();
    }

    public Task<bool> ExistsAsync(string identifier, string licensePlate)
    {
        return _dataset.AnyAsync(c => c.Identifier == identifier || c.LicensePlate == licensePlate);
    }

    public Task<bool> IsRented(string identifier)
    {
        return _dataset
            .Include(c => c.Rents)
            .AnyAsync(c => c.Rents != null && c.Rents.Any(x => x.ReturnDate == null));
    }

    public async Task CreateAsync(MotorcycleEntity entity)
    {
        await _dataset.AddAsync(entity);
        await _context.SaveChangesAsync();
    }

    public Task UpdateAsync(MotorcycleEntity entity)
    {
        entity.DateUpdated = DateTime.UtcNow;
        _context.Update(entity).State = EntityState.Modified;
        return _context.SaveChangesAsync();
    }

    public Task DeleteAsync(MotorcycleEntity entity)
    {
        entity.DateDeleted = DateTime.UtcNow;
        _context.Update(entity).State = EntityState.Modified;
        return _context.SaveChangesAsync();
    }
}