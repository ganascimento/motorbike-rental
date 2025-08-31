using System.ComponentModel.DataAnnotations;
using MotorBike.Rental.Business.ValidationAttributes;
using MotorBike.Rental.Domain.Entities;

namespace MotorBike.Rental.Business.Contracts.Motorcycle;

public class CreateMotorcycleDto
{
    [Required]
    [MaxLength(100)]
    public required string Identificador { get; set; }

    [Required]
    [MaxCurrentYear]
    public required int Ano { get; set; }

    [Required]
    [MaxLength(100)]
    public required string Modelo { get; set; }

    [Required]
    [MercosulPlate]
    public required string Placa { get; set; }

    public MotorcycleEntity Parse()
    {
        var motorcycle = new MotorcycleEntity
        {
            Identifier = Identificador,
            LicensePlate = Placa,
            Model = Modelo,
            Year = Ano
        };

        motorcycle.NormalizeLicensePlace();

        return motorcycle;
    }
}