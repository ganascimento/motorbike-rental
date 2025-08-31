using MotorBike.Rental.Business.Contracts.Motorcycle;
using MotorBike.Rental.Business.Interfaces;
using MotorBike.Rental.Domain.Messaging;
using MotorBike.Rental.Domain.Repositories;

namespace MotorBike.Rental.Business.Services;

public class MotorcycleService : IMotorcycleService
{
    private readonly IMotorcycleRepository _motorcycleRepository;
    private readonly IMessagePublish _messagePublish;

    public MotorcycleService(IMotorcycleRepository motorcycleRepository, IMessagePublish messagePublish)
    {
        _motorcycleRepository = motorcycleRepository;
        _messagePublish = messagePublish;
    }

    public async Task<List<MotorcycleResultDto>> FilterAsync(string? licensePlate)
    {
        var motorcycles = await _motorcycleRepository.FilterAsync(licensePlate);

        return motorcycles.Select(motorcycle => new MotorcycleResultDto(motorcycle)).ToList();
    }

    public async Task<MotorcycleResultDto?> GetByIdAsync(string identifier)
    {
        var motorcycle = await _motorcycleRepository.GetByIdAsync(identifier);
        if (motorcycle == null)
            throw new KeyNotFoundException("Moto não encontrada");

        return new MotorcycleResultDto(motorcycle);
    }

    public async Task CreateAsync(CreateMotorcycleDto dto)
    {
        var motorcycleEntity = dto.Parse();
        await _messagePublish.CreateMotorcycleAsync(motorcycleEntity);
    }

    public async Task UpdateAsync(string identifier, UpdateMotorcycleDto dto)
    {
        var motorcycle = await _motorcycleRepository.GetByIdAsync(identifier);
        if (motorcycle == null)
            throw new KeyNotFoundException("Dados inválidos");

        motorcycle.LicensePlate = dto.NormalizeLicensePlace();
        await _motorcycleRepository.UpdateAsync(motorcycle);
    }

    public async Task DeleteAsync(string identifier)
    {
        var motorcycle = await _motorcycleRepository.GetByIdIncludeAsync(identifier);
        if (motorcycle == null || !motorcycle.CanDelete())
            throw new KeyNotFoundException("Dados inválidos");

        await _motorcycleRepository.DeleteAsync(motorcycle);
    }
}