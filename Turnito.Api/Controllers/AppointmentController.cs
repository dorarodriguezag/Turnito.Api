using Microsoft.AspNetCore.Mvc;
using Turnito.Application.DTOs.Appointment;
using Turnito.Application.UseCases.Appointment;

namespace Turnito.Api.Controllers;

[ApiController]
[Route("api/appointments")]
public class AppointmentController : ControllerBase
{
    private readonly CreateAppointment _createAppointment;
    private readonly GetAppointments _getAppointments;

    public AppointmentController(
        CreateAppointment createAppointment,
        GetAppointments getAppointments
        )
    {
        _createAppointment = createAppointment;
        _getAppointments = getAppointments;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateAppointmentRequest request)
    {
        try
        {
            var result = await _createAppointment.ExecuteAsync(request);
            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _getAppointments.ExecuteAsync();
        return Ok(result);
    }
}
