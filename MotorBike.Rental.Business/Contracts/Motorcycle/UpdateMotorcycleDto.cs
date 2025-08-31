using System.ComponentModel.DataAnnotations;
using MotorBike.Rental.Business.ValidationAttributes;

namespace MotorBike.Rental.Business.Contracts.Motorcycle;

public class UpdateMotorcycleDto
{
    [Required]
    [MercosulPlate]
    public required string Placa { get; set; }

    public string NormalizeLicensePlace()
    {
        return new string(Placa.Where(char.IsLetterOrDigit).ToArray());
    }
}