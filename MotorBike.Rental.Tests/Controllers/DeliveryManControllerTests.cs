using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using MotorBike.Rental.Application.Controllers;
using MotorBike.Rental.Business.Contracts.DeliveryMan;
using MotorBike.Rental.Business.Contracts.Application;
using MotorBike.Rental.Business.Interfaces;

namespace MotorBike.Rental.Tests.Controllers;

public class DeliveryManControllerTests
{
    private readonly Mock<IDeliveryManService> _serviceMock;
    private readonly Mock<ILogger<DeliveryManController>> _loggerMock;
    private readonly DeliveryManController _controller;

    public DeliveryManControllerTests()
    {
        _serviceMock = new Mock<IDeliveryManService>();
        _loggerMock = new Mock<ILogger<DeliveryManController>>();
        _controller = new DeliveryManController(_serviceMock.Object, _loggerMock.Object);
    }

    [Fact]
    public async Task Create_ShouldReturnCreated_WhenSuccess()
    {
        var dto = new CreateDeliveryManDto
        {
            Identificador = "123",
            Nome = "Teste",
            Cnpj = "12345678000199",
            Data_nascimento = DateTime.Now.AddYears(-20),
            Numero_cnh = "12345678901",
            Tipo_cnh = "A"
        };

        _serviceMock.Setup(s => s.CreateAsync(dto)).Returns(Task.CompletedTask);

        var result = await _controller.Create(dto);

        Assert.IsType<CreatedResult>(result);
    }

    [Fact]
    public async Task Create_ShouldReturnBadRequest_WhenExceptionThrown()
    {
        var dto = new CreateDeliveryManDto
        {
            Identificador = "123",
            Nome = "Teste",
            Cnpj = "12345678000199",
            Data_nascimento = DateTime.Now.AddYears(-20),
            Numero_cnh = "12345678901",
            Tipo_cnh = "A"
        };

        _serviceMock.Setup(s => s.CreateAsync(dto)).ThrowsAsync(new Exception("Erro"));

        var result = await _controller.Create(dto);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        var baseResult = Assert.IsType<BaseResultDto>(badRequest.Value);
        Assert.Equal("Erro", baseResult.Mensagem);
    }

    [Fact]
    public async Task UpdateImage_ShouldReturnCreated_WhenSuccess()
    {
        var dto = new UpdateImageDeliveryManDto { Imagem_cnh = "imagem" };
        var id = "123";

        _serviceMock.Setup(s => s.UpdateImageAsync(id, dto)).Returns(Task.CompletedTask);

        var result = await _controller.UpdateImage(id, dto);

        Assert.IsType<CreatedResult>(result);
    }

    [Fact]
    public async Task UpdateImage_ShouldReturnBadRequest_WhenExceptionThrown()
    {
        var dto = new UpdateImageDeliveryManDto { Imagem_cnh = "imagem" };
        var id = "123";

        _serviceMock.Setup(s => s.UpdateImageAsync(id, dto)).ThrowsAsync(new Exception("ErroImagem"));

        var result = await _controller.UpdateImage(id, dto);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        var baseResult = Assert.IsType<BaseResultDto>(badRequest.Value);
        Assert.Equal("ErroImagem", baseResult.Mensagem);
    }
}