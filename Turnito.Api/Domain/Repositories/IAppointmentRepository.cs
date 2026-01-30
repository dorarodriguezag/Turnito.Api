using Turnito.Domain.Entities;

namespace Turnito.Domain.Repositories;

public interface IAppointmentRepository
{
    Task AddAsync(Appointment appointment);
    Task<IReadOnlyList<Appointment>> GetByDateAsync(DateOnly date);
    Task<List<Appointment>> GetAllAsync();
}
