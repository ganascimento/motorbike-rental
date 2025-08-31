using Microsoft.AspNetCore.Mvc;
using MotorBike.Rental.Application.Controllers.Base;
using MotorBike.Rental.Business.Contracts.Motorcycle;
using MotorBike.Rental.Business.Interfaces;

namespace MotorBike.Rental.Application.Controllers;

[ApiController]
[Route("motos")]
public class MotorcycleController : BaseController
{
    private readonly IMotorcycleService _motorcycleService;
    private readonly ILogger<MotorcycleController> _logger;

    public MotorcycleController(
        IMotorcycleService motorcycleService,
        ILogger<MotorcycleController> logger)
    {
        _motorcycleService = motorcycleService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> Filter([FromQuery] string? placa)
    {
        try
        {
            _logger.LogInformation("Iniciando filtro de motos. Placa: {Placa}", placa);
            var motorcycles = await _motorcycleService.FilterAsync(placa);
            _logger.LogInformation("Filtro de motos realizado com sucesso. Quantidade: {Count}", motorcycles?.Count() ?? 0);

            return Ok(motorcycles);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao filtrar motos. Placa: {Placa}", placa);
            return BadRequest(ex.Message);
        }
    }

    [HttpGet]
    [Route("{id}")]
    public async Task<IActionResult> GetById([FromRoute] string id)
    {
        try
        {
            _logger.LogInformation("Buscando moto por ID: {Id}", id);
            var motorcycle = await _motorcycleService.GetByIdAsync(id);
            _logger.LogInformation("Moto encontrada para ID: {Id}", id);

            return Ok(motorcycle);
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning(ex, "Moto não encontrada para ID: {Id}", id);

            return NotFound(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao buscar moto por ID: {Id}", id);
            return BadRequest(ex.Message);
        }
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateMotorcycleDto dto)
    {
        try
        {
            _logger.LogInformation("Iniciando criação de moto. Dados: {@dto}", dto);
            await _motorcycleService.CreateAsync(dto);
            _logger.LogInformation("Moto criada com sucesso.");

            return Created();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao criar moto. Dados: {@dto}", dto);
            return BadRequest(ex.Message);
        }
    }

    [HttpPut]
    [Route("{id}/placa")]
    public async Task<IActionResult> Update([FromRoute] string id, [FromBody] UpdateMotorcycleDto dto)
    {
        try
        {
            _logger.LogInformation("Iniciando atualização de placa da moto {Id}. Dados: {@dto}", id, dto);
            await _motorcycleService.UpdateAsync(id, dto);
            _logger.LogInformation("Placa da moto {Id} modificada com sucesso.", id);

            return OkMessage("Placa modificada com sucesso");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao atualizar placa da moto {Id}. Dados: {@dto}", id, dto);
            return BadRequest(ex.Message);
        }
    }

    [HttpDelete]
    [Route("{id}")]
    public async Task<IActionResult> Delete([FromRoute] string id)
    {
        try
        {
            _logger.LogInformation("Iniciando exclusão da moto {Id}", id);
            await _motorcycleService.DeleteAsync(id);
            _logger.LogInformation("Moto {Id} excluída com sucesso.", id);

            return Ok();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao excluir moto {Id}", id);
            return BadRequest(ex.Message);
        }
    }
}