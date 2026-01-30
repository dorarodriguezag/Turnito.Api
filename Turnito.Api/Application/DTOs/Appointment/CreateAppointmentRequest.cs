namespace Turnito.Application.DTOs.Appointment;

public class CreateAppointmentRequest
{
    public int ServiceId { get; set; }
    public DateOnly Date { get; set; }
    public TimeOnly StartTime { get; set; }
    public string ClientName { get; set; } = default!;
}
