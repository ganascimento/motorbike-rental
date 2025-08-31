using MotorBike.Rental.Domain.Entities.Base;

namespace MotorBike.Rental.Domain.Entities;

public class RentEntity : BaseEntity
{
    public RentEntity()
    {
        StartDate = DateTime.UtcNow.AddDays(1);
    }

    public DateTime StartDate { get; private set; }
    public required DateTime EndDate { get; set; }
    public required DateTime EstimatedEndDate { get; set; }
    public DateTime? ReturnDate { get; set; }
    public decimal? TotalValue { get; set; }
    public Guid DeliveryManId { get; set; }
    public Guid RentalPlanId { get; set; }
    public Guid MotorcycleId { get; set; }

    public virtual required DeliveryManEntity DeliveryMan { get; set; }
    public virtual required RentalPlanEntity RentalPlan { get; set; }
    public virtual required MotorcycleEntity Motorcycle { get; set; }

    public int TotalUseDays()
    {
        if (ReturnDate == null)
            throw new KeyNotFoundException("Dados inválidos");

        var endDate = new DateTime(EndDate.Year, EndDate.Month, EndDate.Day);
        var returnDate = new DateTime(ReturnDate.Value.Year, ReturnDate.Value.Month, ReturnDate.Value.Day);
        var diff = (endDate - returnDate).Days;
        var totalDays = RentalPlan.Days;

        if (diff > 0)
            totalDays -= diff;
        else if (diff < 0)
            totalDays += Math.Abs(diff);

        return totalDays;
    }
}