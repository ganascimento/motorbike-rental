using System.ComponentModel.DataAnnotations;

namespace MotorBike.Rental.Business.Contracts.DeliveryMan;

public class UpdateImageDeliveryManDto
{
    [Required]
    public required string Imagem_cnh { get; set; }
}