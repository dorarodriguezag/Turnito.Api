using Microsoft.EntityFrameworkCore;
using Turnito.Domain.Entities;
using Turnito.Domain.Repositories;
using Turnito.Infrastructure.Persistence;

namespace Turnito.Infrastructure.Repositories;

public class ScheduleRepository : IScheduleRepository
{
    private readonly ApplicationDbContext _context;

    public ScheduleRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Schedule schedule)
    {
        await _context.Schedules.AddAsync(schedule);
        await _context.SaveChangesAsync();
    }

    public async Task<IReadOnlyList<Schedule>> GetByDayAsync(DayOfWeek dayOfWeek)
    {
        return await _context.Schedules
            .Where(s => s.DayOfWeek == dayOfWeek)
            .ToListAsync();
    }
}
