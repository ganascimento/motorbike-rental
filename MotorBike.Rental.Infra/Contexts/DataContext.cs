using Microsoft.EntityFrameworkCore;
using MotorBike.Rental.Domain.Entities;
using MotorBike.Rental.Infra.Mappings;
using MotorBike.Rental.Infra.Seeds;

namespace MotorBike.Rental.Infra.Contexts;

public class DataContext : DbContext
{
    public DbSet<DeliveryManEntity> DeliveryMan { get; set; }
    public DbSet<MotorcycleEntity> Motorcycle { get; set; }
    public DbSet<RentalPlanEntity> RentalPlan { get; set; }
    public DbSet<RentEntity> Rent { get; set; }

    public DataContext(DbContextOptions<DataContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<DeliveryManEntity>(new DeliveryManMapping().Configure);
        modelBuilder.Entity<MotorcycleEntity>(new MotorcycleMapping().Configure);
        modelBuilder.Entity<RentalPlanEntity>(new RentalPlanMapping().Configure);
        modelBuilder.Entity<RentEntity>(new RentMapping().Configure);

        RentalPlanSeed.Seed(modelBuilder);
    }
}