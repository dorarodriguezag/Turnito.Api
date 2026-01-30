using Turnito.Api.Domain.Repositories;
using Turnito.Application.DTOs.Service;

namespace Turnito.Application.UseCases.Service;

public class GetServiceById
{
    private readonly IServiceRepository _serviceRepository;

    public GetServiceById(IServiceRepository serviceRepository)
    {
        _serviceRepository = serviceRepository;
    }

    public async Task<ServiceResponse> Execute(int id)
    {
        var service = await _serviceRepository.GetByIdAsync(id);

        if (service is null)
            throw new KeyNotFoundException($"Service with id {id} not found");

        return new ServiceResponse
        {
            Id = service.Id,
            Name = service.Name,
            DurationInMinutes = service.DurationInMinutes
        };
    }
}
