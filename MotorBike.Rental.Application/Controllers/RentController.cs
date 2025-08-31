using Microsoft.AspNetCore.Mvc;
using MotorBike.Rental.Application.Controllers.Base;
using MotorBike.Rental.Business.Contracts.Rent;
using MotorBike.Rental.Business.Interfaces;

namespace MotorBike.Rental.Application.Controllers;

[ApiController]
[Route("locacao")]
public class RentController : BaseController
{
    private readonly IRentService _rentService;
    private readonly ILogger<RentController> _logger;

    public RentController(
        IRentService rentService,
        ILogger<RentController> logger)
    {
        _rentService = rentService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        try
        {
            _logger.LogInformation("Iniciando busca de todas as locações.");
            var result = await _rentService.GetAllAsync();
            _logger.LogInformation("Busca de locações realizada com sucesso. Quantidade: {Count}", result?.Count() ?? 0);

            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao buscar todas as locações.");
            return BadRequest(ex.Message);
        }
    }

    [HttpGet]
    [Route("{id}")]
    public async Task<IActionResult> GetById([FromRoute] Guid id)
    {
        try
        {
            _logger.LogInformation("Buscando locação por ID: {Id}", id);
            var rent = await _rentService.GetByIdAsync(id);
            _logger.LogInformation("Locação encontrada para ID: {Id}", id);

            return Ok(rent);
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning(ex, "Locação não encontrada para ID: {Id}", id);
            return NotFound(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao buscar locação por ID: {Id}", id);
            return BadRequest(ex.Message);
        }
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateRentDto dto)
    {
        try
        {
            _logger.LogInformation("Iniciando criação de locação. Dados: {@dto}", dto);
            await _rentService.CreateAsync(dto);
            _logger.LogInformation("Locação criada com sucesso.");

            return Created();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao criar locação. Dados: {@dto}", dto);
            return BadRequest(ex.Message);
        }
    }

    [HttpPut]
    [Route("{id}/devolucao")]
    public async Task<IActionResult> Return([FromRoute] Guid id, [FromBody] ReturnRentDto dto)
    {
        try
        {
            _logger.LogInformation("Iniciando devolução da locação {Id}. Dados: {@dto}", id, dto);
            await _rentService.ReturnAsync(id, dto);
            _logger.LogInformation("Devolução da locação {Id} informada com sucesso.", id);

            return OkMessage("Data de devolução informada com sucesso");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao informar devolução da locação {Id}. Dados: {@dto}", id, dto);
            return BadRequest(ex.Message);
        }
    }
}