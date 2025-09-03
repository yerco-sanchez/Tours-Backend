namespace Aplication.DTOs.ServicesManagment;

public class LimitedTourServicePutDto
{
    public Guid ServiceId { get; set; }
    public string? Description { get; set; }
    public string? Location { get; set; }
}
