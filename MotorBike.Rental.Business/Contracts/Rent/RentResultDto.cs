using MotorBike.Rental.Domain.Entities;

namespace MotorBike.Rental.Business.Contracts.Rent;

public class RentResultDto
{
    public Guid Identificador { get; set; }
    public decimal Valor_diaria { get; set; }
    public string Entregador_id { get; set; }
    public string Moto_id { get; set; }
    public DateTime Data_inicio { get; set; }
    public DateTime Data_termino { get; set; }
    public DateTime Data_previsao_termino { get; set; }
    public DateTime? Data_devolucao { get; set; }
    public decimal? Valor_total { get; set; }

    public RentResultDto(RentEntity entity)
    {
        Identificador = entity.Id;
        Valor_diaria = entity.RentalPlan.ValuePerDay;
        Entregador_id = entity.DeliveryMan.Identifier;
        Moto_id = entity.Motorcycle.Identifier;
        Data_inicio = entity.StartDate;
        Data_termino = entity.EndDate;
        Data_previsao_termino = entity.EstimatedEndDate;
        Data_devolucao = entity.ReturnDate;
        Valor_total = entity.TotalValue;
    }
}