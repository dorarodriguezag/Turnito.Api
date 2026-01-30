namespace Turnito.Domain.Entities;

public class Service
{
    public int Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public int DurationInMinutes { get; private set; }

    // Required by EF Core
    protected Service() { }

    public Service(string name, int durationInMinutes)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Service name cannot be empty");

        if (durationInMinutes <= 0)
            throw new ArgumentException("Duration must be greater than zero");

        Name = name;
        DurationInMinutes = durationInMinutes;
    }
}
