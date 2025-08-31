using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MotorBike.Rental.Domain.Entities;

namespace MotorBike.Rental.Infra.Mappings;

public class RentMapping : IEntityTypeConfiguration<RentEntity>
{
    public void Configure(EntityTypeBuilder<RentEntity> builder)
    {
        builder.ToTable("Rent");

        builder.HasKey(u => u.Id);

        builder
            .Property(p => p.StartDate)
            .IsRequired();

        builder
            .Property(p => p.EndDate)
            .IsRequired();

        builder
            .Property(p => p.EstimatedEndDate)
            .IsRequired();

        builder
            .Property(p => p.ReturnDate)
            .IsRequired(false);

        builder
            .Property(p => p.TotalValue)
            .IsRequired(false);

        builder
            .HasOne(p => p.DeliveryMan)
            .WithMany(p => p.Rents)
            .HasForeignKey(p => p.DeliveryManId);

        builder
            .HasOne(p => p.Motorcycle)
            .WithMany(p => p.Rents)
            .HasForeignKey(p => p.MotorcycleId);

        builder
            .HasOne(p => p.RentalPlan)
            .WithMany(p => p.Rents)
            .HasForeignKey(p => p.RentalPlanId);

        builder
            .Property(p => p.DateCreated)
            .ValueGeneratedOnAdd()
            .HasDefaultValueSql("NOW()");

        builder
            .Property(p => p.DateUpdated)
            .ValueGeneratedOnAddOrUpdate()
            .HasDefaultValueSql("NOW()");
    }
}