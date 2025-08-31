
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using MotorBike.Rental.Application.Controllers;
using MotorBike.Rental.Business.Contracts.Motorcycle;
using MotorBike.Rental.Business.Interfaces;

namespace MotorBike.Rental.Tests.Controllers;

public class MotorcycleControllerTests
{
    private readonly Mock<IMotorcycleService> _serviceMock;
    private readonly Mock<ILogger<MotorcycleController>> _loggerMock;
    private readonly MotorcycleController _controller;

    public MotorcycleControllerTests()
    {
        _serviceMock = new Mock<IMotorcycleService>();
        _loggerMock = new Mock<ILogger<MotorcycleController>>();
        _controller = new MotorcycleController(_serviceMock.Object, _loggerMock.Object);
    }

    [Fact]
    public async Task Filter_ReturnsOk_WithMotorcycles()
    {
        var motorcycles = new List<MotorcycleResultDto> {
            new MotorcycleResultDto(new Domain.Entities.MotorcycleEntity {
                Identifier = "ID1", Year = 2022, Model = "ModelX", LicensePlate = "ABC1234"
            })
        };
        _serviceMock.Setup(s => s.FilterAsync("ABC1234")).ReturnsAsync(motorcycles);

        var result = await _controller.Filter("ABC1234");

        var okResult = Assert.IsType<OkObjectResult>(result);
        var value = Assert.IsAssignableFrom<IEnumerable<MotorcycleResultDto>>(okResult.Value);
        Assert.Single(value);
    }

    [Fact]
    public async Task Filter_ReturnsBadRequest_OnException()
    {
        _serviceMock.Setup(s => s.FilterAsync(It.IsAny<string>())).ThrowsAsync(new Exception("Error"));

        var result = await _controller.Filter("XYZ9999");

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        Assert.NotNull(badRequest.Value);
        var baseResult = Assert.IsType<MotorBike.Rental.Business.Contracts.Application.BaseResultDto>(badRequest.Value);
        Assert.Contains("Error", baseResult.Mensagem);
    }

    [Fact]
    public async Task GetById_ReturnsOk_WhenFound()
    {
        var dto = new MotorcycleResultDto(new Domain.Entities.MotorcycleEntity
        {
            Identifier = "ID2",
            Year = 2023,
            Model = "ModelY",
            LicensePlate = "DEF5678"
        });
        _serviceMock.Setup(s => s.GetByIdAsync("ID2")).ReturnsAsync(dto);

        var result = await _controller.GetById("ID2");

        var okResult = Assert.IsType<OkObjectResult>(result);
        var value = Assert.IsType<MotorcycleResultDto>(okResult.Value);
        Assert.Equal("ID2", value.Identificador);
    }

    [Fact]
    public async Task GetById_ReturnsNotFound_OnKeyNotFound()
    {
        _serviceMock.Setup(s => s.GetByIdAsync("ID3")).ThrowsAsync(new KeyNotFoundException("Not found"));

        var result = await _controller.GetById("ID3");

        var notFound = Assert.IsType<NotFoundObjectResult>(result);
        Assert.NotNull(notFound.Value);
        var baseResult = Assert.IsType<MotorBike.Rental.Business.Contracts.Application.BaseResultDto>(notFound.Value);
        Assert.Contains("Not found", baseResult.Mensagem);
    }

    [Fact]
    public async Task GetById_ReturnsBadRequest_OnException()
    {
        _serviceMock.Setup(s => s.GetByIdAsync("ID4")).ThrowsAsync(new Exception("General error"));

        var result = await _controller.GetById("ID4");

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        Assert.NotNull(badRequest.Value);
        var baseResult = Assert.IsType<MotorBike.Rental.Business.Contracts.Application.BaseResultDto>(badRequest.Value);
        Assert.Contains("General error", baseResult.Mensagem);
    }

    [Fact]
    public async Task Create_ReturnsCreated_OnSuccess()
    {
        var dto = new CreateMotorcycleDto
        {
            Identificador = "ID5",
            Ano = 2024,
            Modelo = "ModelZ",
            Placa = "GHI4321"
        };
        _serviceMock.Setup(s => s.CreateAsync(dto)).Returns(Task.CompletedTask);

        var result = await _controller.Create(dto);

        Assert.IsType<CreatedResult>(result);
    }

    [Fact]
    public async Task Create_ReturnsBadRequest_OnException()
    {
        var dto = new CreateMotorcycleDto
        {
            Identificador = "ID6",
            Ano = 2025,
            Modelo = "ModelA",
            Placa = "JKL8765"
        };
        _serviceMock.Setup(s => s.CreateAsync(dto)).ThrowsAsync(new Exception("Create error"));

        var result = await _controller.Create(dto);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        Assert.NotNull(badRequest.Value);
        var baseResult = Assert.IsType<MotorBike.Rental.Business.Contracts.Application.BaseResultDto>(badRequest.Value);
        Assert.Contains("Create error", baseResult.Mensagem);
    }

    [Fact]
    public async Task Update_ReturnsOkMessage_OnSuccess()
    {
        var dto = new UpdateMotorcycleDto
        {
            Placa = "MNO1234"
        };
        _serviceMock.Setup(s => s.UpdateAsync("ID7", dto)).Returns(Task.CompletedTask);

        var result = await _controller.Update("ID7", dto);

        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.NotNull(okResult.Value);
        var baseResult = Assert.IsType<MotorBike.Rental.Business.Contracts.Application.BaseResultDto>(okResult.Value);
        Assert.Equal("Placa modificada com sucesso", baseResult.Mensagem);
    }

    [Fact]
    public async Task Update_ReturnsBadRequest_OnException()
    {
        var dto = new UpdateMotorcycleDto
        {
            Placa = "PQR5678"
        };
        _serviceMock.Setup(s => s.UpdateAsync("ID8", dto)).ThrowsAsync(new Exception("Update error"));

        var result = await _controller.Update("ID8", dto);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        Assert.NotNull(badRequest.Value);
        var baseResult = Assert.IsType<MotorBike.Rental.Business.Contracts.Application.BaseResultDto>(badRequest.Value);
        Assert.Contains("Update error", baseResult.Mensagem);
    }

    [Fact]
    public async Task Delete_ReturnsOk_OnSuccess()
    {
        _serviceMock.Setup(s => s.DeleteAsync("ID9")).Returns(Task.CompletedTask);

        var result = await _controller.Delete("ID9");

        Assert.IsType<OkResult>(result);
    }

    [Fact]
    public async Task Delete_ReturnsBadRequest_OnException()
    {
        _serviceMock.Setup(s => s.DeleteAsync("ID10")).ThrowsAsync(new Exception("Delete error"));

        var result = await _controller.Delete("ID10");

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        Assert.NotNull(badRequest.Value);
        var baseResult = Assert.IsType<MotorBike.Rental.Business.Contracts.Application.BaseResultDto>(badRequest.Value);
        Assert.Contains("Delete error", baseResult.Mensagem);
    }
}