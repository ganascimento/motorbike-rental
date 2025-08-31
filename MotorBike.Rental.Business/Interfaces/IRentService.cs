using MotorBike.Rental.Business.Contracts.Rent;

namespace MotorBike.Rental.Business.Interfaces;

public interface IRentService
{
    Task<List<RentResultDto>> GetAllAsync();
    Task<RentResultDto> GetByIdAsync(Guid id);
    Task CreateAsync(CreateRentDto dto);
    Task ReturnAsync(Guid id, ReturnRentDto dto);
}