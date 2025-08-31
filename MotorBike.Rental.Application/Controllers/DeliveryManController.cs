using Microsoft.AspNetCore.Mvc;
using MotorBike.Rental.Application.Controllers.Base;
using MotorBike.Rental.Business.Contracts.DeliveryMan;
using MotorBike.Rental.Business.Interfaces;

namespace MotorBike.Rental.Application.Controllers;

[ApiController]
[Route("entregadores")]
public class DeliveryManController : BaseController
{
    private readonly IDeliveryManService _deliveryManService;
    private readonly ILogger<DeliveryManController> _logger;

    public DeliveryManController(
        IDeliveryManService deliveryManService,
        ILogger<DeliveryManController> logger)
    {
        _deliveryManService = deliveryManService;
        _logger = logger;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateDeliveryManDto dto)
    {
        try
        {
            _logger.LogInformation("Iniciando criação de entregador. Dados: {@dto}", dto);
            await _deliveryManService.CreateAsync(dto);
            _logger.LogInformation("Entregador criado com sucesso.");

            return Created();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao criar entregador. Dados: {@dto}", dto);
            return BadRequest(ex.Message);
        }
    }

    [HttpPost]
    [Route("{id}/cnh")]
    public async Task<IActionResult> UpdateImage([FromRoute] string id, [FromBody] UpdateImageDeliveryManDto dto)
    {
        try
        {
            _logger.LogInformation("Iniciando atualização de imagem CNH do entregador {Id}. Dados: {@dto}", id, dto);
            await _deliveryManService.UpdateImageAsync(id, dto);
            _logger.LogInformation("Imagem CNH do entregador {Id} atualizada com sucesso.", id);

            return Created();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao atualizar imagem CNH do entregador {Id}. Dados: {@dto}", id, dto);
            return BadRequest(ex.Message);
        }
    }
}