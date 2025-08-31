using MotorBike.Rental.Domain.Entities;

namespace MotorBike.Rental.Business.Contracts.Motorcycle;

public class MotorcycleResultDto
{
    public string Identificador { get; set; }
    public int Ano { get; set; }
    public string Modelo { get; set; }
    public string Placa { get; set; }

    public MotorcycleResultDto(MotorcycleEntity entity)
    {
        Identificador = entity.Identifier;
        Ano = entity.Year;
        Modelo = entity.Model;
        Placa = entity.LicensePlate;
    }
}