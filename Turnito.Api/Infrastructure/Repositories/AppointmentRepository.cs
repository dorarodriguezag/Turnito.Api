using Microsoft.EntityFrameworkCore;
using Turnito.Domain.Entities;
using Turnito.Domain.Repositories;
using Turnito.Infrastructure.Persistence;

namespace Turnito.Infrastructure.Repositories;

public class AppointmentRepository : IAppointmentRepository
{
    private readonly ApplicationDbContext _context;

    public AppointmentRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Appointment appointment)
    {
        await _context.Appointments.AddAsync(appointment);
        await _context.SaveChangesAsync();
    }

    public async Task<IReadOnlyList<Appointment>> GetByDateAsync(DateOnly date)
    {
        return await _context.Appointments
            .Where(a => a.Date == date)
            .ToListAsync();
    }

    public async Task<List<Appointment>> GetAllAsync()
    {
        return await _context.Appointments
            .OrderBy(a => a.Date)
            .ThenBy(a => a.TimeRange.Start)
            .ToListAsync();
    }
}
