using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MotorBike.Rental.Domain.Entities;

namespace MotorBike.Rental.Infra.Mappings;

public class DeliveryManMapping : IEntityTypeConfiguration<DeliveryManEntity>
{
    public void Configure(EntityTypeBuilder<DeliveryManEntity> builder)
    {
        builder.ToTable("DeliveryMan");

        builder.HasKey(u => u.Id);

        builder
            .Property(p => p.Identifier)
            .IsRequired();
        builder
            .HasIndex(p => p.Identifier)
            .IsUnique();

        builder
            .Property(p => p.Name)
            .IsRequired();

        builder
            .Property(p => p.Cnpj)
            .IsRequired();
        builder
            .HasIndex(p => p.Cnpj)
            .IsUnique();

        builder
            .Property(p => p.BirthDate)
            .IsRequired();

        builder
            .Property(p => p.Cnh)
            .IsRequired();
        builder
            .HasIndex(p => p.Cnh)
            .IsUnique();

        builder
            .Property(p => p.CnhType)
            .IsRequired();

        builder
            .Property(p => p.CnhImagePath)
            .IsRequired(false);

        builder
            .HasMany(p => p.Rents)
            .WithOne(p => p.DeliveryMan)
            .HasForeignKey(p => p.DeliveryManId);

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