using System.Diagnostics.CodeAnalysis;
using Turnito.Domain.ValueObjects;

namespace Turnito.Domain.Entities;

public class Schedule
{
    public int Id { get; private set; }
    public DayOfWeek DayOfWeek { get; private set; }
    public required TimeRange WorkingHours { get; init; }

    protected Schedule() { }

    [SetsRequiredMembers]
    public Schedule(DayOfWeek dayOfWeek, TimeRange workingHours)
    {
        if (workingHours == null)
            throw new ArgumentException("Working hours are required");

        DayOfWeek = dayOfWeek;
        WorkingHours = workingHours;
    }
}


