using Turnito.Api.Domain.Repositories;
using Turnito.Application.DTOs.Service;
using ServiceEntity = Turnito.Domain.Entities.Service;


namespace Turnito.Application.UseCases.Service;

public class CreateService
{
    private readonly IServiceRepository _serviceRepository;

    public CreateService(IServiceRepository serviceRepository)
    {
        _serviceRepository = serviceRepository;
    }

    public async Task<ServiceResponse> Execute(CreateServiceRequest request)
    {
        var service = new ServiceEntity(
            request.Name,
            request.DurationInMinutes
        );

        await _serviceRepository.AddAsync(service);

        return new ServiceResponse
        {
            Id = service.Id,
            Name = service.Name,
            DurationInMinutes = service.DurationInMinutes
        };
    }
}
