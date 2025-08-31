using MotorBike.Rental.Business.Contracts.Rent;
using MotorBike.Rental.Business.Interfaces;
using MotorBike.Rental.Domain.Repositories;

namespace MotorBike.Rental.Business.Services;

public class RentService : IRentService
{
    private readonly IRentRepository _rentRepository;
    private readonly IDeliveryManRepository _deliveryManRepository;
    private readonly IMotorcycleRepository _motorcycleRepository;
    private readonly IRentalPlanRepository _rentalPlanRepository;

    public RentService(
        IRentRepository rentRepository,
        IDeliveryManRepository deliveryManRepository,
        IMotorcycleRepository motorcycleRepository,
        IRentalPlanRepository rentalPlanRepository)
    {
        _rentRepository = rentRepository;
        _deliveryManRepository = deliveryManRepository;
        _motorcycleRepository = motorcycleRepository;
        _rentalPlanRepository = rentalPlanRepository;
    }

    public async Task<List<RentResultDto>> GetAllAsync()
    {
        var rents = await _rentRepository.GetAllAsync();
        return rents.Select(rent => new RentResultDto(rent)).ToList();
    }

    public async Task<RentResultDto> GetByIdAsync(Guid id)
    {
        var rent = await _rentRepository.GetByIdAsync(id);
        if (rent == null)
            throw new KeyNotFoundException("Locação não encontrada");

        return new RentResultDto(rent);
    }

    public async Task CreateAsync(CreateRentDto dto)
    {
        var motorcycle = await _motorcycleRepository.GetByIdAsync(dto.Moto_id);
        if (motorcycle == null)
            throw new KeyNotFoundException("Dados inválidos");

        var motorcycleIsRented = await _motorcycleRepository.IsRented(motorcycle.Identifier);
        if (motorcycleIsRented)
            throw new KeyNotFoundException("Dados inválidos");

        var deliveryMan = await _deliveryManRepository.GetByIdAsync(dto.Entregador_id);
        if (deliveryMan == null || !deliveryMan.CanRent())
            throw new KeyNotFoundException("Dados inválidos");

        var rentalPlan = await _rentalPlanRepository.GetByDayAsync(dto.Plano);
        if (rentalPlan == null)
            throw new KeyNotFoundException("Dados inválidos");

        await _rentRepository.CreateAsync(new Domain.Entities.RentEntity
        {
            DeliveryMan = deliveryMan,
            EndDate = dto.Data_termino,
            EstimatedEndDate = dto.Data_previsao_termino,
            Motorcycle = motorcycle,
            RentalPlan = rentalPlan,
        });
    }

    public async Task ReturnAsync(Guid id, ReturnRentDto dto)
    {
        var rent = await _rentRepository.GetByIdAsync(id);
        if (rent == null || rent.ReturnDate != null)
            throw new KeyNotFoundException("Dados inválidos");

        rent.ReturnDate = dto.Data_devolucao;

        var totalDays = rent.TotalUseDays();
        decimal totalValue = 0;

        if (totalDays == rent.RentalPlan.Days)
            totalValue = rent.RentalPlan.ValuePerDay * totalDays;
        else if (totalDays < rent.RentalPlan.Days)
        {
            totalValue = rent.RentalPlan.ValuePerDay * totalDays;
            var diff = rent.RentalPlan.Days - totalDays;
            totalValue += rent.RentalPlan.ValuePerDay * diff * (rent.RentalPlan.PercentagePenalty / 100);
        }
        else
        {
            totalValue = rent.RentalPlan.ValuePerDay * rent.RentalPlan.Days;
            var diff = totalDays - rent.RentalPlan.Days;
            totalValue += diff * 50;
        }

        rent.TotalValue = totalValue;

        await _rentRepository.UpdateAsync(rent);
    }
}