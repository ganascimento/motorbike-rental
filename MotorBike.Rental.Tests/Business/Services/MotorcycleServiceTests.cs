
using Moq;
using MotorBike.Rental.Business.Contracts.Motorcycle;
using MotorBike.Rental.Business.Services;
using MotorBike.Rental.Domain.Entities;
using MotorBike.Rental.Domain.Repositories;
using MotorBike.Rental.Domain.Messaging;

namespace MotorBike.Rental.Tests.Business.Services;

public class MotorcycleServiceTests
{
    private readonly Mock<IMotorcycleRepository> _repositoryMock;
    private readonly Mock<IMessagePublish> _messagePublishMock;
    private readonly MotorcycleService _service;

    public MotorcycleServiceTests()
    {
        _repositoryMock = new Mock<IMotorcycleRepository>();
        _messagePublishMock = new Mock<IMessagePublish>();
        _service = new MotorcycleService(_repositoryMock.Object, _messagePublishMock.Object);
    }

    [Fact]
    public async Task FilterAsync_ShouldReturnMotorcycles_WhenFound()
    {
        var motorcycles = new List<MotorcycleEntity>
        {
            new MotorcycleEntity { Identifier = "M1", Year = 2020, Model = "ModelX", LicensePlate = "ABC1234" },
            new MotorcycleEntity { Identifier = "M2", Year = 2021, Model = "ModelY", LicensePlate = "XYZ5678" }
        };
        _repositoryMock.Setup(r => r.FilterAsync(null)).ReturnsAsync(motorcycles);

        var result = await _service.FilterAsync(null);

        Assert.Equal(2, result.Count);
        Assert.Equal("M1", result[0].Identificador);
        Assert.Equal("M2", result[1].Identificador);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnMotorcycle_WhenExists()
    {
        var entity = new MotorcycleEntity { Identifier = "M1", Year = 2020, Model = "ModelX", LicensePlate = "ABC1234" };
        _repositoryMock.Setup(r => r.GetByIdAsync("M1")).ReturnsAsync(entity);

        var result = await _service.GetByIdAsync("M1");

        Assert.NotNull(result);
        Assert.Equal("M1", result.Identificador);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldThrow_WhenNotFound()
    {
        _repositoryMock.Setup(r => r.GetByIdAsync("M2")).ReturnsAsync((MotorcycleEntity?)null);

        var ex = await Assert.ThrowsAsync<KeyNotFoundException>(() => _service.GetByIdAsync("M2"));
        Assert.Equal("Moto não encontrada", ex.Message);
    }

    [Fact]
    public async Task CreateAsync_ShouldPublishMotorcycle()
    {
        var dto = new CreateMotorcycleDto
        {
            Identificador = "M1",
            Ano = 2020,
            Modelo = "ModelX",
            Placa = "ABC1234"
        };
        _messagePublishMock.Setup(m => m.CreateMotorcycleAsync(It.IsAny<MotorcycleEntity>())).Returns(Task.CompletedTask);

        await _service.CreateAsync(dto);

        _messagePublishMock.Verify(m => m.CreateMotorcycleAsync(It.IsAny<MotorcycleEntity>()), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_ShouldUpdateMotorcycle_WhenExists()
    {
        var entity = new MotorcycleEntity { Identifier = "M1", Year = 2020, Model = "ModelX", LicensePlate = "ABC1234" };
        var dto = new UpdateMotorcycleDto { Placa = "XYZ5678" };
        _repositoryMock.Setup(r => r.GetByIdAsync("M1")).ReturnsAsync(entity);
        _repositoryMock.Setup(r => r.UpdateAsync(entity)).Returns(Task.CompletedTask);

        await _service.UpdateAsync("M1", dto);

        _repositoryMock.Verify(r => r.UpdateAsync(entity), Times.Once);
        Assert.Equal("XYZ5678", entity.LicensePlate);
    }

    [Fact]
    public async Task UpdateAsync_ShouldThrow_WhenNotFound()
    {
        var dto = new UpdateMotorcycleDto { Placa = "XYZ5678" };
        _repositoryMock.Setup(r => r.GetByIdAsync("M2")).ReturnsAsync((MotorcycleEntity?)null);

        var ex = await Assert.ThrowsAsync<KeyNotFoundException>(() => _service.UpdateAsync("M2", dto));
        Assert.Equal("Dados inválidos", ex.Message);
    }


    private class DeletableMotorcycleEntity : MotorcycleEntity
    {
        private readonly bool _canDelete;
        public DeletableMotorcycleEntity(bool canDelete)
        {
            _canDelete = canDelete;
        }
        public override bool CanDelete() => _canDelete;
    }

    [Fact]
    public async Task DeleteAsync_ShouldDeleteMotorcycle_WhenCanDelete()
    {
        var entity = new DeletableMotorcycleEntity(true)
        {
            Identifier = "M1",
            Year = 2020,
            Model = "ModelX",
            LicensePlate = "ABC1234"
        };
        _repositoryMock.Setup(r => r.GetByIdIncludeAsync("M1")).ReturnsAsync(entity);
        _repositoryMock.Setup(r => r.DeleteAsync(entity)).Returns(Task.CompletedTask);

        await _service.DeleteAsync("M1");

        _repositoryMock.Verify(r => r.DeleteAsync(entity), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_ShouldThrow_WhenNotFoundOrCannotDelete()
    {
        _repositoryMock.Setup(r => r.GetByIdIncludeAsync("M2")).ReturnsAsync((MotorcycleEntity?)null);

        var ex = await Assert.ThrowsAsync<KeyNotFoundException>(() => _service.DeleteAsync("M2"));
        Assert.Equal("Dados inválidos", ex.Message);

        var entity = new DeletableMotorcycleEntity(false)
        {
            Identifier = "M3",
            Year = 2021,
            Model = "ModelY",
            LicensePlate = "XYZ5678"
        };
        _repositoryMock.Setup(r => r.GetByIdIncludeAsync("M3")).ReturnsAsync(entity);

        var ex2 = await Assert.ThrowsAsync<KeyNotFoundException>(() => _service.DeleteAsync("M3"));
        Assert.Equal("Dados inválidos", ex2.Message);
    }
}