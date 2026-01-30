namespace Turnito.Application.DTOs.Appointment;

public class AppointmentResponse
{
    public int Id { get; set; }
    public int ServiceId { get; set; }
    public DateOnly Date { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
    public string ClientName { get; set; } = string.Empty;
}
