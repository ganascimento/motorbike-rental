using MotorBike.Rental.Domain.Entities.Base;
using MotorBike.Rental.Domain.Enums;

namespace MotorBike.Rental.Domain.Entities;

public class DeliveryManEntity : BaseEntity
{
    public required string Identifier { get; set; }
    public required string Name { get; set; }
    public required string Cnpj { get; set; }
    public required DateTime BirthDate { get; set; }
    public required string Cnh { get; set; }
    public required CnhEnum CnhType { get; set; }
    public string? CnhImagePath { get; set; }

    public ICollection<RentEntity>? Rents { get; set; }

    public bool CanRent()
    {
        if (CnhType == CnhEnum.B)
            return false;

        return true;
    }
}