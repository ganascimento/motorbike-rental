using Microsoft.AspNetCore.Mvc;
using MotorBike.Rental.Business.Contracts.Application;

namespace MotorBike.Rental.Application.Controllers.Base;

public class BaseController : ControllerBase
{
    protected IActionResult BadRequest(string message)
    {
        return base.BadRequest(new BaseResultDto(message));
    }

    protected IActionResult NotFound(string message)
    {
        return base.NotFound(new BaseResultDto(message));
    }

    protected IActionResult OkMessage(string message)
    {
        return base.Ok(new BaseResultDto(message));
    }
}