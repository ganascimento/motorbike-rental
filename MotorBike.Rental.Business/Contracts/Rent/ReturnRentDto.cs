using System.ComponentModel.DataAnnotations;

namespace MotorBike.Rental.Business.Contracts.Rent;

public class ReturnRentDto
{
    [Required]
    public required DateTime Data_devolucao { get; set; }    
}