using MotorBike.Rental.Domain.Entities.Base;

namespace MotorBike.Rental.Domain.Entities;

public class MotorcycleEntity : BaseEntity
{
    public required string Identifier { get; set; }
    public required int Year { get; set; }
    public required string Model { get; set; }
    public required string LicensePlate { get; set; }

    public ICollection<RentEntity>? Rents { get; set; }

    public virtual bool CanDelete()
    {
        if (Rents?.Count > 0)
            return false;

        return true;
    }

    public void NormalizeLicensePlace()
    {
        LicensePlate = new string(LicensePlate.Where(char.IsLetterOrDigit).ToArray());
    }
}