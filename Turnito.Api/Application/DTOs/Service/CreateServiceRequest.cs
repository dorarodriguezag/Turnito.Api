namespace Turnito.Application.DTOs.Service;

public class CreateServiceRequest
{
    public string Name { get; set; } = string.Empty;
    public int DurationInMinutes { get; set; }
}