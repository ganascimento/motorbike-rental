using System.ComponentModel.DataAnnotations;

namespace MotorBike.Rental.Business.Contracts.Rent;

public class CreateRentDto
{
    [Required]
    [MaxLength(100)]
    public required string Entregador_id { get; set; }

    [Required]
    [MaxLength(100)]
    public required string Moto_id { get; set; }

    [Required]
    public required DateTime Data_inicio { get; set; }

    [Required]
    public required DateTime Data_termino { get; set; }

    [Required]
    public required DateTime Data_previsao_termino { get; set; }

    [Required]
    public required int Plano { get; set; }
}