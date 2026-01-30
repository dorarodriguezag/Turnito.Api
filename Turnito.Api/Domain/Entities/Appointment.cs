using Turnito.Domain.ValueObjects;

namespace Turnito.Domain.Entities;

public class Appointment
{
    public int Id { get; private set; }
    public int ServiceId { get; private set; }
    public DateOnly Date { get; private set; }
    public TimeRange TimeRange { get; private set; } = null!;
    public string ClientName { get; private set; } = null!;

    protected Appointment() { } // EF Core

    public Appointment(
        int serviceId,
        DateOnly date,
        TimeRange timeRange,
        string clientName)
    {
        if (serviceId <= 0)
            throw new ArgumentException("Service is required");

        if (string.IsNullOrWhiteSpace(clientName))
            throw new ArgumentException("Client name is required");

        ServiceId = serviceId;
        Date = date;
        TimeRange = timeRange;
        ClientName = clientName;
    }
}
