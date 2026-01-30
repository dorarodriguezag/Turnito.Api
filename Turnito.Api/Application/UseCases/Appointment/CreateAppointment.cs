using Turnito.Application.DTOs.Appointment;
using Turnito.Domain.Entities;
using Turnito.Domain.Repositories;
using Turnito.Domain.ValueObjects;
using Turnito.Application.UseCases.Service;

namespace Turnito.Application.UseCases.Appointment;

public class CreateAppointment
{
    private readonly IAppointmentRepository _appointmentRepository;
    private readonly GetServiceById _getServiceById;
    private readonly IScheduleRepository _scheduleRepository;

    public CreateAppointment(
        IAppointmentRepository appointmentRepository,
        GetServiceById getServiceById,
        IScheduleRepository scheduleRepository)
    {
        _appointmentRepository = appointmentRepository;
        _getServiceById = getServiceById;
        _scheduleRepository = scheduleRepository;
    }

    public async Task<AppointmentResponse> ExecuteAsync(CreateAppointmentRequest request)
    {
        // 1️⃣ Service
        var service = await _getServiceById.Execute(request.ServiceId);

        // 2️⃣ Schedule
        var dayOfWeek = request.Date.DayOfWeek;
        var schedules = await _scheduleRepository.GetByDayAsync(dayOfWeek);

        if (!schedules.Any())
            throw new InvalidOperationException("No schedule for this day");

        var schedule = schedules.First();

        // 3️⃣ Time calculation
        var endTime = request.StartTime.AddMinutes(service.DurationInMinutes);
        var appointmentRange = new TimeRange(request.StartTime, endTime);

        if (!schedule.WorkingHours.Overlaps(appointmentRange) &&
            !(schedule.WorkingHours.Start <= appointmentRange.Start &&
              schedule.WorkingHours.End >= appointmentRange.End))
        {
            throw new InvalidOperationException("Appointment outside working hours");
        }

        // 4️⃣ Overlap check
        var appointments = await _appointmentRepository.GetByDateAsync(request.Date);

        if (appointments.Any(a => a.TimeRange.Overlaps(appointmentRange)))
            throw new InvalidOperationException("Time slot already booked");

        // 5️⃣ Persist
        var appointment = new Domain.Entities.Appointment(
            request.ServiceId,
            request.Date,
            appointmentRange,
            request.ClientName
        );

        await _appointmentRepository.AddAsync(appointment);

        return new AppointmentResponse
        {
            Id = appointment.Id,
            ServiceId = appointment.ServiceId,
            Date = appointment.Date,
            StartTime = appointment.TimeRange.Start,
            EndTime = appointment.TimeRange.End,
            ClientName = appointment.ClientName
        };
    }
}
