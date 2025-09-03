namespace Aplication.DTOs.ServicesManagment;

public class TourServiceCreatedDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = null!;
    public string TourServiceType { get; set; } = null!;
    public string Supplier { get; set; } = null!;
    public string? Description { get; set; }
    public string? Location { get; set; }
    public ICollection<PhotoBasicDataDto> Photos { get; set; } = [];
}
