using System.ComponentModel;

namespace MotorBike.Rental.Domain.Enums;

public enum CnhEnum : short
{
    [Description("Categoria A")]
    A = 0,

    [Description("Categoria A")]
    B = 1,

    [Description("Categoria A + B")]
    AB = 2
}