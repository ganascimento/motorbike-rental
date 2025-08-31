using System.ComponentModel.DataAnnotations;
using MotorBike.Rental.Business.ValidationAttributes;
using MotorBike.Rental.Domain.Entities;
using MotorBike.Rental.Domain.Enums;

namespace MotorBike.Rental.Business.Contracts.DeliveryMan;

public class CreateDeliveryManDto
{
    [Required]
    [MaxLength(100)]
    public required string Identificador { get; set; }

    [Required]
    [MaxLength(100)]
    public required string Nome { get; set; }

    [Required]
    [Cnpj]
    public required string Cnpj { get; set; }

    [Required]
    public required DateTime Data_nascimento { get; set; }

    [Required]
    [MaxLength(11)]
    [RegularExpression(@"^\d+$", ErrorMessage = "O campo deve conter apenas números.")]
    public required string Numero_cnh { get; set; }

    [Required]
    [MaxLength(2)]
    [RegularExpression("^(A|B|AB)$", ErrorMessage = "O tipo de CNH deve ser A, B ou AB.")]
    public required string Tipo_cnh { get; set; }

    public string? Imagem_cnh { get; set; }

    public DeliveryManEntity Parse()
    {
        Enum.TryParse<CnhEnum>(Tipo_cnh, ignoreCase: true, out var cnhType);

        return new DeliveryManEntity
        {
            BirthDate = Data_nascimento,
            Cnh = Numero_cnh,
            CnhType = cnhType,
            Cnpj = Cnpj,
            Identifier = Identificador,
            Name = Nome,
        };
    }
}