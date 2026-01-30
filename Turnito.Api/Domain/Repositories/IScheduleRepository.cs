using Turnito.Domain.Entities;
namespace Turnito.Domain.Repositories;

public interface IScheduleRepository

{
    Task AddAsync(Schedule schedule);

    Task<IReadOnlyList<Schedule>> GetByDayAsync(DayOfWeek dayOfWeek);
}