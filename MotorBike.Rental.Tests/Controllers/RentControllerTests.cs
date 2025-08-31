using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using MotorBike.Rental.Application.Controllers;
using MotorBike.Rental.Business.Contracts.Rent;
using MotorBike.Rental.Business.Interfaces;
using MotorBike.Rental.Business.Contracts.Application;

namespace MotorBike.Rental.Tests.Controllers;

public class RentControllerTests
{
    private readonly Mock<IRentService> _serviceMock;
    private readonly Mock<ILogger<RentController>> _loggerMock;
    private readonly RentController _controller;

    public RentControllerTests()
    {
        _serviceMock = new Mock<IRentService>();
        _loggerMock = new Mock<ILogger<RentController>>();
        _controller = new RentController(_serviceMock.Object, _loggerMock.Object);
    }

    [Fact]
    public async Task GetAll_ReturnsOk_WithRents()
    {
        var rentEntity = new Domain.Entities.RentEntity
        {
            Id = Guid.NewGuid(),
            EndDate = DateTime.Today.AddDays(1),
            EstimatedEndDate = DateTime.Today.AddDays(1),
            DeliveryMan = new Domain.Entities.DeliveryManEntity
            {
                Identifier = "D1",
                Name = "Test Name",
                Cnpj = "12345678901234",
                BirthDate = DateTime.Today.AddYears(-30),
                Cnh = "1234567890",
                CnhType = Domain.Enums.CnhEnum.A
            },
            Motorcycle = new Domain.Entities.MotorcycleEntity
            {
                Identifier = "M1",
                Year = 2020,
                Model = "ModelX",
                LicensePlate = "ABC1234"
            },
            RentalPlan = new Domain.Entities.RentalPlanEntity
            {
                Days = 1,
                ValuePerDay = 100,
                PercentagePenalty = 10
            }
        };
        var rents = new List<RentResultDto> {
            new RentResultDto(rentEntity)
        };
        _serviceMock.Setup(s => s.GetAllAsync()).ReturnsAsync(rents);

        var result = await _controller.GetAll();

        var okResult = Assert.IsType<OkObjectResult>(result);
        var value = Assert.IsAssignableFrom<IEnumerable<RentResultDto>>(okResult.Value);
        Assert.Single(value);
    }

    [Fact]
    public async Task GetAll_ReturnsBadRequest_OnException()
    {
        _serviceMock.Setup(s => s.GetAllAsync()).ThrowsAsync(new Exception("Error"));

        var result = await _controller.GetAll();

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        var baseResult = Assert.IsType<BaseResultDto>(badRequest.Value);
        Assert.Contains("Error", baseResult.Mensagem);
    }

    [Fact]
    public async Task GetById_ReturnsOk_WhenFound()
    {
        var id = Guid.NewGuid();
        var rentEntity = new Domain.Entities.RentEntity
        {
            Id = id,
            EndDate = DateTime.Today.AddDays(1),
            EstimatedEndDate = DateTime.Today.AddDays(1),
            DeliveryMan = new Domain.Entities.DeliveryManEntity
            {
                Identifier = "D2",
                Name = "Test Name",
                Cnpj = "12345678901234",
                BirthDate = DateTime.Today.AddYears(-30),
                Cnh = "1234567890",
                CnhType = Domain.Enums.CnhEnum.A
            },
            Motorcycle = new Domain.Entities.MotorcycleEntity
            {
                Identifier = "M2",
                Year = 2021,
                Model = "ModelY",
                LicensePlate = "DEF5678"
            },
            RentalPlan = new Domain.Entities.RentalPlanEntity
            {
                Days = 1,
                ValuePerDay = 200,
                PercentagePenalty = 15
            }
        };
        var dto = new RentResultDto(rentEntity);
        _serviceMock.Setup(s => s.GetByIdAsync(id)).ReturnsAsync(dto);

        var result = await _controller.GetById(id);

        var okResult = Assert.IsType<OkObjectResult>(result);
        var value = Assert.IsType<RentResultDto>(okResult.Value);
        Assert.Equal(id, value.Identificador);
    }

    [Fact]
    public async Task GetById_ReturnsNotFound_OnKeyNotFound()
    {
        var id = Guid.NewGuid();
        _serviceMock.Setup(s => s.GetByIdAsync(id)).ThrowsAsync(new KeyNotFoundException("Not found"));

        var result = await _controller.GetById(id);

        var notFound = Assert.IsType<NotFoundObjectResult>(result);
        var baseResult = Assert.IsType<BaseResultDto>(notFound.Value);
        Assert.Contains("Not found", baseResult.Mensagem);
    }

    [Fact]
    public async Task GetById_ReturnsBadRequest_OnException()
    {
        var id = Guid.NewGuid();
        _serviceMock.Setup(s => s.GetByIdAsync(id)).ThrowsAsync(new Exception("General error"));

        var result = await _controller.GetById(id);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        var baseResult = Assert.IsType<BaseResultDto>(badRequest.Value);
        Assert.Contains("General error", baseResult.Mensagem);
    }

    [Fact]
    public async Task Create_ReturnsCreated_OnSuccess()
    {
        var dto = new CreateRentDto
        {
            Entregador_id = "D3",
            Moto_id = "M3",
            Data_inicio = DateTime.Today,
            Data_termino = DateTime.Today.AddDays(2),
            Data_previsao_termino = DateTime.Today.AddDays(2),
            Plano = 1
        };
        _serviceMock.Setup(s => s.CreateAsync(dto)).Returns(Task.CompletedTask);

        var result = await _controller.Create(dto);

        Assert.IsType<CreatedResult>(result);
    }

    [Fact]
    public async Task Create_ReturnsBadRequest_OnException()
    {
        var dto = new CreateRentDto
        {
            Entregador_id = "D4",
            Moto_id = "M4",
            Data_inicio = DateTime.Today,
            Data_termino = DateTime.Today.AddDays(3),
            Data_previsao_termino = DateTime.Today.AddDays(3),
            Plano = 2
        };
        _serviceMock.Setup(s => s.CreateAsync(dto)).ThrowsAsync(new Exception("Create error"));

        var result = await _controller.Create(dto);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        var baseResult = Assert.IsType<BaseResultDto>(badRequest.Value);
        Assert.Contains("Create error", baseResult.Mensagem);
    }

    [Fact]
    public async Task Return_ReturnsOkMessage_OnSuccess()
    {
        var id = Guid.NewGuid();
        var dto = new ReturnRentDto
        {
            Data_devolucao = DateTime.Today.AddDays(1)
        };
        _serviceMock.Setup(s => s.ReturnAsync(id, dto)).Returns(Task.CompletedTask);

        var result = await _controller.Return(id, dto);

        var okResult = Assert.IsType<OkObjectResult>(result);
        var baseResult = Assert.IsType<BaseResultDto>(okResult.Value);
        Assert.Equal("Data de devolução informada com sucesso", baseResult.Mensagem);
    }

    [Fact]
    public async Task Return_ReturnsBadRequest_OnException()
    {
        var id = Guid.NewGuid();
        var dto = new ReturnRentDto
        {
            Data_devolucao = DateTime.Today.AddDays(2)
        };
        _serviceMock.Setup(s => s.ReturnAsync(id, dto)).ThrowsAsync(new Exception("Return error"));

        var result = await _controller.Return(id, dto);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        var baseResult = Assert.IsType<BaseResultDto>(badRequest.Value);
        Assert.Contains("Return error", baseResult.Mensagem);
    }
}