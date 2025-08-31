namespace MotorBike.Rental.Business.Contracts.Application;

public class BaseResultDto
{
    public BaseResultDto(string mensagem)
    {
        Mensagem = mensagem;
    }

    public string Mensagem { get; set; }
}