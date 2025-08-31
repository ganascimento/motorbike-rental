using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MotorBike.Rental.Domain.Entities;

namespace MotorBike.Rental.Infra.Mappings;

public class RentalPlanMapping : IEntityTypeConfiguration<RentalPlanEntity>
{
    public void Configure(EntityTypeBuilder<RentalPlanEntity> builder)
    {
        builder.ToTable("RentalPlan");

        builder.HasKey(u => u.Id);

        builder
            .Property(p => p.Days)
            .IsRequired(true);
        builder
            .HasIndex(p => p.Days)
            .IsUnique();

        builder
            .Property(p => p.ValuePerDay)
            .IsRequired(true);

        builder
            .Property(p => p.PercentagePenalty)
            .IsRequired(true);

        builder
            .HasMany(p => p.Rents)
            .WithOne(p => p.RentalPlan)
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