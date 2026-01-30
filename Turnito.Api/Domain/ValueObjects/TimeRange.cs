namespace Turnito.Domain.ValueObjects;

public class TimeRange
{
    public TimeOnly Start { get; }
    public TimeOnly End { get; }

    public TimeRange(TimeOnly start, TimeOnly end)
    {
        if (end <= start)
            throw new ArgumentException("End time must be after start time");

        Start = start;
        End = end;
    }

    public bool Overlaps(TimeRange other)
    {
        return Start < other.End && End > other.Start;
    }
}
