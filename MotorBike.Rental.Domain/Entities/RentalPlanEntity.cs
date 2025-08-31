using MotorBike.Rental.Domain.Entities.Base;

namespace MotorBike.Rental.Domain.Entities;

public class RentalPlanEntity : BaseEntity
{
    public required int Days { get; set; }
    public required decimal ValuePerDay { get; set; }
    public required decimal PercentagePenalty { get; set; }
    
    public ICollection<RentEntity>? Rents { get; set; }
}