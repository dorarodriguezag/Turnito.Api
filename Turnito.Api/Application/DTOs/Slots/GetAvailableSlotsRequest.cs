namespace Turnito.Application.DTOs.Slots;

public class GetAvailableSlotsRequest
{
    public DateOnly Date { get; set; }
    public int ServiceId { get; set; }
}
