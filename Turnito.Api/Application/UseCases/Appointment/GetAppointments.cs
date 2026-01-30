using Turnito.Application.DTOs.Appointment;
using Turnito.Domain.Repositories;

namespace Turnito.Application.UseCases.Appointment;

public class GetAppointments
{
    private readonly IAppointmentRepository _appointmentRepository;

    public GetAppointments(IAppointmentRepository appointmentRepository)
    {
        _appointmentRepository = appointmentRepository;
    }

    public async Task<List<AppointmentResponse>> ExecuteAsync()
    {
        var appointments = await _appointmentRepository.GetAllAsync();

        return appointments.Select(a => new AppointmentResponse
        {
            Id = a.Id,
            ServiceId = a.ServiceId,
            Date = a.Date,
            StartTime = a.TimeRange.Start,
            EndTime = a.TimeRange.End,
            ClientName = a.ClientName
        }).ToList();
    }
}
