using Microsoft.EntityFrameworkCore;
using MotorBike.Rental.Domain.Entities;
using MotorBike.Rental.Domain.Repositories;
using MotorBike.Rental.Infra.Contexts;

namespace MotorBike.Rental.Infra.Repositories;

public class DeliveryManRepository : IDeliveryManRepository
{
    private DbSet<DeliveryManEntity> _dataset;
    private DataContext _context;

    public DeliveryManRepository(DataContext context)
    {
        _dataset = context.Set<DeliveryManEntity>();
        _context = context;
    }

    public Task<DeliveryManEntity?> GetByIdAsync(string identifier)
    {
        return _dataset
            .Where(c => c.Identifier == identifier && c.DateDeleted == null)
            .FirstOrDefaultAsync();
    }

    public Task<bool> ExistsAsync(string identifier, string cnpj, string cnh)
    {
        return _dataset
            .AnyAsync(c => c.Identifier == identifier ||
                c.Cnpj == cnpj ||
                c.Cnh == cnh);
    }

    public async Task CreateAsync(DeliveryManEntity entity)
    {
        await _dataset.AddAsync(entity);
        await _context.SaveChangesAsync();
    }

    public Task UpdateAsync(DeliveryManEntity entity)
    {
        entity.DateUpdated = DateTime.UtcNow;
        _context.Update(entity).State = EntityState.Modified;
        return _context.SaveChangesAsync();
    }
}