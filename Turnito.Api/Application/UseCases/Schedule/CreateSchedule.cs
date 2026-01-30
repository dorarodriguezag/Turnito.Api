using Turnito.Application.DTOs.Schedule;
using Turnito.Domain.Repositories;
using Turnito.Domain.ValueObjects;
using ScheduleEntity = Turnito.Domain.Entities.Schedule;

namespace Turnito.Application.UseCases.Schedule;

public class CreateSchedule
{
    private readonly IScheduleRepository _scheduleRepository;

    public CreateSchedule(IScheduleRepository scheduleRepository)
    {
        _scheduleRepository = scheduleRepository;
    }

    public async Task<ScheduleResponse> ExecuteAsync(CreateScheduleRequest request)
    {
        // 1️⃣ Create Value Object (validates time range)
        var workingHours = new TimeRange(
            request.StartTime,
            request.EndTime
        );

        // 2️⃣ Business rule: one schedule per day
        var existingSchedules =
            await _scheduleRepository.GetByDayAsync(request.DayOfWeek);

        if (existingSchedules.Any())
        {
            throw new InvalidOperationException(
                $"Schedule already exists for {request.DayOfWeek}"
            );
        }

        // 3️⃣ Create Domain Entity
        var schedule = new ScheduleEntity(
            request.DayOfWeek,
            workingHours
        );

        // 4️⃣ Persist
        await _scheduleRepository.AddAsync(schedule);

        // 5️⃣ Map to DTO
        return new ScheduleResponse
        {
            Id = schedule.Id,
            DayOfWeek = schedule.DayOfWeek,
            StartTime = schedule.WorkingHours.Start,
            EndTime = schedule.WorkingHours.End
        };
    }
}
