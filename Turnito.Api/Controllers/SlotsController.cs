using Microsoft.AspNetCore.Mvc;
using Turnito.Application.DTOs.Slots;
using Turnito.Application.UseCases.Slots;

namespace Turnito.Api.Controllers;

[ApiController]
[Route("api/slots")]
public class SlotsController : ControllerBase
{
    private readonly GetAvailableSlots _getAvailableSlots;

    public SlotsController(GetAvailableSlots getAvailableSlots)
    {
        _getAvailableSlots = getAvailableSlots;
    }

    [HttpGet("available")]
    public async Task<IActionResult> GetAvailableSlots(
        [FromQuery] GetAvailableSlotsRequest request)
    {
        var result = await _getAvailableSlots.ExecuteAsync(request);
        return Ok(result);
    }
}
