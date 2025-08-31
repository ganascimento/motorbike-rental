using Moq;
using MotorBike.Rental.Business.Contracts.DeliveryMan;
using MotorBike.Rental.Business.Services;
using MotorBike.Rental.Domain.Entities;
using MotorBike.Rental.Domain.Enums;
using MotorBike.Rental.Domain.Repositories;

namespace MotorBike.Rental.Tests.Business.Services;

public class DeliveryManServiceTests
{
    private readonly Mock<IDeliveryManRepository> _repositoryMock;
    private readonly DeliveryManService _service;

    public DeliveryManServiceTests()
    {
        _repositoryMock = new Mock<IDeliveryManRepository>();
        _service = new DeliveryManService(_repositoryMock.Object);
    }

    [Fact]
    public async Task CreateAsync_ShouldCreate_WhenNotExists()
    {
        var dto = new CreateDeliveryManDto
        {
            Identificador = "D1",
            Nome = "John Doe",
            Cnpj = "12345678901234",
            Data_nascimento = DateTime.Today.AddYears(-30),
            Numero_cnh = "1234567890",
            Tipo_cnh = "A"
        };
        _repositoryMock.Setup(r => r.ExistsAsync(dto.Identificador, dto.Cnpj, dto.Numero_cnh)).ReturnsAsync(false);
        _repositoryMock.Setup(r => r.CreateAsync(It.IsAny<DeliveryManEntity>())).Returns(Task.CompletedTask);

        await _service.CreateAsync(dto);

        _repositoryMock.Verify(r => r.CreateAsync(It.IsAny<DeliveryManEntity>()), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_ShouldThrow_WhenExists()
    {
        var dto = new CreateDeliveryManDto
        {
            Identificador = "D2",
            Nome = "Jane Doe",
            Cnpj = "98765432109876",
            Data_nascimento = DateTime.Today.AddYears(-25),
            Numero_cnh = "0987654321",
            Tipo_cnh = "B"
        };
        _repositoryMock.Setup(r => r.ExistsAsync(dto.Identificador, dto.Cnpj, dto.Numero_cnh)).ReturnsAsync(true);

        var ex = await Assert.ThrowsAsync<KeyNotFoundException>(() => _service.CreateAsync(dto));
        Assert.Contains("Dados inválidos", ex.Message);
    }

    [Fact]
    public async Task CreateAsync_ShouldSaveImage_WhenImagemCnhProvided()
    {
        var dto = new CreateDeliveryManDto
        {
            Identificador = "D3",
            Nome = "Image Test",
            Cnpj = "11122233344455",
            Data_nascimento = DateTime.Today.AddYears(-40),
            Numero_cnh = "1122334455",
            Tipo_cnh = "AB",
            Imagem_cnh = "data:image/png;base64,aGVsbG8="
        };
        _repositoryMock.Setup(r => r.ExistsAsync(dto.Identificador, dto.Cnpj, dto.Numero_cnh)).ReturnsAsync(false);
        _repositoryMock.Setup(r => r.CreateAsync(It.IsAny<DeliveryManEntity>())).Returns(Task.CompletedTask);

        await _service.CreateAsync(dto);

        _repositoryMock.Verify(r => r.CreateAsync(It.IsAny<DeliveryManEntity>()), Times.Once);
    }

    [Fact]
    public async Task UpdateImageAsync_ShouldUpdate_WhenDeliveryManExists()
    {
        var identifier = "D4";
        var entity = new DeliveryManEntity
        {
            Identifier = identifier,
            Name = "Update Test",
            Cnpj = "55566677788899",
            BirthDate = DateTime.Today.AddYears(-35),
            Cnh = "5566778899",
            CnhType = CnhEnum.A
        };
        var dto = new UpdateImageDeliveryManDto
        {
            Imagem_cnh = "data:image/png;base64,aGVsbG8="
        };
        _repositoryMock.Setup(r => r.GetByIdAsync(identifier)).ReturnsAsync(entity);
        _repositoryMock.Setup(r => r.UpdateAsync(entity)).Returns(Task.CompletedTask);

        await _service.UpdateImageAsync(identifier, dto);

        _repositoryMock.Verify(r => r.UpdateAsync(entity), Times.Once);
    }

    [Fact]
    public async Task UpdateImageAsync_ShouldThrow_WhenDeliveryManNotFound()
    {
        var identifier = "D5";
        var dto = new UpdateImageDeliveryManDto
        {
            Imagem_cnh = "data:image/png;base64,aGVsbG8="
        };
        _repositoryMock.Setup(r => r.GetByIdAsync(identifier)).ReturnsAsync((DeliveryManEntity?)null);

        var ex = await Assert.ThrowsAsync<KeyNotFoundException>(() => _service.UpdateImageAsync(identifier, dto));
        Assert.Contains("Dados inválidos", ex.Message);
    }

    [Fact]
    public async Task SaveImageAsync_ShouldThrow_WhenBase64IsInvalid()
    {
        var dto = new CreateDeliveryManDto
        {
            Identificador = "D6",
            Nome = "Invalid Image",
            Cnpj = "00011122233344",
            Data_nascimento = DateTime.Today.AddYears(-20),
            Numero_cnh = "0011223344",
            Tipo_cnh = "A",
            Imagem_cnh = "invalid_base64"
        };
        _repositoryMock.Setup(r => r.ExistsAsync(dto.Identificador, dto.Cnpj, dto.Numero_cnh)).ReturnsAsync(false);

        await Assert.ThrowsAsync<InvalidOperationException>(() => _service.CreateAsync(dto));
    }
}