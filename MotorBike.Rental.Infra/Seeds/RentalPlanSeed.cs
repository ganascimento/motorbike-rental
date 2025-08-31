using Microsoft.EntityFrameworkCore;
using MotorBike.Rental.Domain.Entities;

namespace MotorBike.Rental.Infra.Seeds;

public static class RentalPlanSeed
{
    public static void Seed(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<RentalPlanEntity>().HasData(
            new RentalPlanEntity
            {
                Id = Guid.Parse("3888a294-1469-42ef-a2c2-5038d6a238c9"),
                Days = 7,
                ValuePerDay = 30,
                PercentagePenalty = 20
            },
            new RentalPlanEntity
            {
                Id = Guid.Parse("51ac04f2-6b66-4d69-aecb-abfe03930204"),
                Days = 15,
                ValuePerDay = 28,
                PercentagePenalty = 40
            },
            new RentalPlanEntity
            {
                Id = Guid.Parse("fe8f9977-8d98-4e13-9bbb-34e34a067fcf"),
                Days = 30,
                ValuePerDay = 22,
                PercentagePenalty = 40
            },
            new RentalPlanEntity
            {
                Id = Guid.Parse("3885d00e-7ae2-4eae-a490-7a5512a400fb"),
                Days = 45,
                ValuePerDay = 20,
                PercentagePenalty = 40
            },
            new RentalPlanEntity
            {
                Id = Guid.Parse("2b293902-7440-4881-947c-0edb2366cc1a"),
                Days = 50,
                ValuePerDay = 18,
                PercentagePenalty = 40
            }
        );
    }
}