using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MotorBike.Rental.Domain.Entities;

namespace MotorBike.Rental.Infra.Mappings;

public class MotorcycleMapping : IEntityTypeConfiguration<MotorcycleEntity>
{
    public void Configure(EntityTypeBuilder<MotorcycleEntity> builder)
    {
        builder.ToTable("Motorcycle");

        builder.HasKey(u => u.Id);

        builder
            .Property(p => p.Identifier)
            .IsRequired();
        builder
            .HasIndex(p => p.Identifier)
            .IsUnique();

        builder
            .Property(p => p.Year)
            .IsRequired();

        builder
            .Property(p => p.Model)
            .IsRequired();

        builder
            .Property(p => p.LicensePlate)
            .IsRequired();
        builder
            .HasIndex(p => p.Identifier)
            .IsUnique();

        builder
            .HasMany(p => p.Rents)
            .WithOne(p => p.Motorcycle)
            .HasForeignKey(p => p.MotorcycleId);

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