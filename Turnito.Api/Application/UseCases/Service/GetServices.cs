using Turnito.Api.Domain.Repositories;
using Turnito.Application.DTOs.Service;

namespace Turnito.Application.UseCases.Service;

public class GetServices
{
    private readonly IServiceRepository _serviceRepository;

    public GetServices(IServiceRepository serviceRepository)
    {
        _serviceRepository = serviceRepository;
    }

    public async Task<List<ServiceResponse>> Execute()
    {
        var services = await _serviceRepository.GetAllAsync();

        return services.Select(service => new ServiceResponse
        {
            Id = service.Id,
            Name = service.Name,
            DurationInMinutes = service.DurationInMinutes
        }).ToList();
    }
}
