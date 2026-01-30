using Turnito.Application.DTOs.Slots;
using Turnito.Application.UseCases.Service;
using Turnito.Domain.Repositories;

namespace Turnito.Application.UseCases.Slots;

public class GetAvailableSlots
{
    private readonly IScheduleRepository _scheduleRepository;
    private readonly GetServiceById _getServiceById;

    public GetAvailableSlots(
        IScheduleRepository scheduleRepository,
        GetServiceById getServiceById)
    {
        _scheduleRepository = scheduleRepository;
        _getServiceById = getServiceById;
    }

    public async Task<IReadOnlyList<AvailableSlotResponse>> ExecuteAsync(
        GetAvailableSlotsRequest request)
    {
        // 1️⃣ Date → DayOfWeek
        var dayOfWeek = request.Date.DayOfWeek;

        // 2️⃣ Load schedule for that day
        var schedules = await _scheduleRepository.GetByDayAsync(dayOfWeek);
        var schedule = schedules.SingleOrDefault();

        if (schedule is null)
            return Array.Empty<AvailableSlotResponse>();

        // 3️⃣ Load service (uses Execute, NOT ExecuteAsync)
        var service = await _getServiceById.Execute(request.ServiceId);

        var slotDuration = TimeSpan.FromMinutes(service.DurationInMinutes);

        // 4️⃣ Generate slots
        var slots = new List<AvailableSlotResponse>();

        var currentStart = schedule.WorkingHours.Start;

        while (currentStart.Add(slotDuration) <= schedule.WorkingHours.End)
        {
            slots.Add(new AvailableSlotResponse
            {
                StartTime = currentStart,
                EndTime = currentStart.Add(slotDuration)
            });

            currentStart = currentStart.Add(slotDuration);
        }

        return slots;
    }
}
