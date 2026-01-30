using Microsoft.AspNetCore.Mvc;
using Turnito.Application.UseCases.Schedule;
using Turnito.Application.DTOs.Schedule;

namespace Turnito.Api.Controllers;

[ApiController]
[Route("api/schedules")]
public class ScheduleController : ControllerBase
{
    private readonly CreateSchedule _createSchedule;

    public ScheduleController(CreateSchedule createSchedule)
    {
        _createSchedule = createSchedule;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateScheduleRequest request)
    {
        try
        {
            var result = await _createSchedule.ExecuteAsync(request);
            return CreatedAtAction(nameof(Create), result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}
