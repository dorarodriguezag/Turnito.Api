using Turnito.Domain.Entities;

namespace Turnito.Api.Domain.Repositories;

public interface IServiceRepository
{
    Task AddAsync(Service service);
    Task<List<Service>> GetAllAsync();
    Task<Service?> GetByIdAsync(int id);
}
