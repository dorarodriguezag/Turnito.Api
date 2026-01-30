using Microsoft.AspNetCore.Mvc;
using Turnito.Application.DTOs.Service;
using Turnito.Application.UseCases.Service;

namespace Turnito.Api.Controllers;

[ApiController]
[Route("api/services")]
public class ServicesController : ControllerBase
{
    private readonly CreateService _createService;
    private readonly GetServices _getServices;
    private readonly GetServiceById _getServiceById;

    public ServicesController(
        CreateService createService,
        GetServices getServices,
        GetServiceById getServiceById
        )
    {
        _createService = createService;
        _getServices = getServices;
        _getServiceById = getServiceById;
    }

    [HttpPost]
    public async Task<IActionResult> CreateService([FromBody] CreateServiceRequest request)
    {
        try
        {
            var result = await _createService.Execute(request);
            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }

    }

    [HttpGet]
    public async Task<IActionResult> GetServices()
    {

        try
        {
            var services = await _getServices.Execute();
            return Ok(services);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetServiceById(int id)
    {
        try
        {
            var service = await _getServiceById.Execute(id);
            return Ok(service);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }
}
