using Moq;
using MotorBike.Rental.Business.Contracts.Rent;
using MotorBike.Rental.Business.Services;
using MotorBike.Rental.Domain.Entities;
using MotorBike.Rental.Domain.Enums;
using MotorBike.Rental.Domain.Repositories;

namespace MotorBike.Rental.Tests.Business.Services;

public class RentServiceTests
{
    private readonly Mock<IRentRepository> _rentRepoMock = new();
    private readonly Mock<IDeliveryManRepository> _deliveryRepoMock = new();
    private readonly Mock<IMotorcycleRepository> _motoRepoMock = new();
    private readonly Mock<IRentalPlanRepository> _planRepoMock = new();

    private RentService CreateService() => new RentService(
        _rentRepoMock.Object,
        _deliveryRepoMock.Object,
        _motoRepoMock.Object,
        _planRepoMock.Object
    );

    private DeliveryManEntity CreateValidDeliveryMan() =>
        new DeliveryManEntity
        {
            Identifier = "DM123",
            Name = "Delivery Man",
            Cnpj = "12345678901234",
            BirthDate = DateTime.UtcNow.AddYears(-25),
            Cnh = "CNH123",
            CnhType = CnhEnum.A
        };

    private MotorcycleEntity CreateValidMotorcycle() =>
        new MotorcycleEntity
        {
            Identifier = "MOTO123",
            Year = 2020,
            Model = "Honda",
            LicensePlate = "ABC1234"
        };

    private RentalPlanEntity CreateValidRentalPlan() =>
        new RentalPlanEntity
        {
            Days = 3,
            ValuePerDay = 100,
            PercentagePenalty = 10
        };

    private RentEntity CreateValidRent()
    {
        var delivery = CreateValidDeliveryMan();
        var moto = CreateValidMotorcycle();
        var plan = CreateValidRentalPlan();

        return new RentEntity
        {
            DeliveryMan = delivery,
            DeliveryManId = delivery.Id,
            Motorcycle = moto,
            MotorcycleId = moto.Id,
            RentalPlan = plan,
            RentalPlanId = plan.Id,
            EndDate = DateTime.UtcNow.AddDays(3),
            EstimatedEndDate = DateTime.UtcNow.AddDays(3)
        };
    }

    [Fact]
    public async Task GetAllAsync_ReturnsAllRents()
    {
        var rents = new List<RentEntity> { CreateValidRent(), CreateValidRent() };
        _rentRepoMock.Setup(x => x.GetAllAsync()).ReturnsAsync(rents);

        var service = CreateService();
        var result = await service.GetAllAsync();

        Assert.Equal(2, result.Count);
    }

    [Fact]
    public async Task GetByIdAsync_RentExists_ReturnsRent()
    {
        var rent = CreateValidRent();
        _rentRepoMock.Setup(x => x.GetByIdAsync(It.IsAny<Guid>())).ReturnsAsync(rent);

        var service = CreateService();
        var result = await service.GetByIdAsync(Guid.NewGuid());

        Assert.NotNull(result);
    }

    [Fact]
    public async Task GetByIdAsync_RentDoesNotExist_ThrowsKeyNotFoundException()
    {
        _rentRepoMock.Setup(x => x.GetByIdAsync(It.IsAny<Guid>())).ReturnsAsync((RentEntity?)null);

        var service = CreateService();
        await Assert.ThrowsAsync<KeyNotFoundException>(() => service.GetByIdAsync(Guid.NewGuid()));
    }

    [Fact]
    public async Task CreateAsync_ValidData_CallsRepositoryCreate()
    {
        var dto = new CreateRentDto
        {
            Moto_id = Guid.NewGuid().ToString(),
            Entregador_id = Guid.NewGuid().ToString(),
            Plano = 3,
            Data_inicio = DateTime.UtcNow,
            Data_termino = DateTime.UtcNow.AddDays(3),
            Data_previsao_termino = DateTime.UtcNow.AddDays(3)
        };

        var moto = CreateValidMotorcycle();
        var delivery = CreateValidDeliveryMan();
        var plan = CreateValidRentalPlan();

        _motoRepoMock.Setup(x => x.GetByIdAsync(It.IsAny<string>())).ReturnsAsync(moto);
        _motoRepoMock.Setup(x => x.IsRented(moto.Identifier)).ReturnsAsync(false);
        _deliveryRepoMock.Setup(x => x.GetByIdAsync(It.IsAny<string>())).ReturnsAsync(delivery);
        _planRepoMock.Setup(x => x.GetByDayAsync(dto.Plano)).ReturnsAsync(plan);

        var service = CreateService();

        await service.CreateAsync(dto);

        _rentRepoMock.Verify(x => x.CreateAsync(It.Is<RentEntity>(
            r => r.Motorcycle == moto &&
                 r.DeliveryMan == delivery &&
                 r.RentalPlan == plan
        )), Times.Once);
    }

    [Fact]
    public async Task ReturnAsync_ValidRent_CalculatesTotalValueAndUpdates()
    {
        var rent = CreateValidRent();
        _rentRepoMock.Setup(x => x.GetByIdAsync(It.IsAny<Guid>())).ReturnsAsync(rent);

        var service = CreateService();
        var dto = new ReturnRentDto { Data_devolucao = DateTime.UtcNow.AddDays(2) };

        await service.ReturnAsync(Guid.NewGuid(), dto);

        _rentRepoMock.Verify(x => x.UpdateAsync(It.Is<RentEntity>(r => r.TotalValue.HasValue && r.TotalValue > 0)), Times.Once);
    }

    [Fact]
    public async Task ReturnAsync_RentAlreadyReturned_ThrowsKeyNotFoundException()
    {
        var rent = CreateValidRent();
        rent.ReturnDate = DateTime.UtcNow;
        _rentRepoMock.Setup(x => x.GetByIdAsync(It.IsAny<Guid>())).ReturnsAsync(rent);

        var service = CreateService();
        var dto = new ReturnRentDto { Data_devolucao = DateTime.UtcNow };

        await Assert.ThrowsAsync<KeyNotFoundException>(() => service.ReturnAsync(Guid.NewGuid(), dto));
    }
}