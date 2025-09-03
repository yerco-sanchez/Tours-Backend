using Aplication.DTOs.Services;

namespace Aplication.DTOs.ServicesManagment;

public class LimitedTourServicePostDto
{
    public Guid TourServiceTypeId { get; set; }
    public Guid SupplierId { get; set; }
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public string? Location { get; set; }
    public List<CreatePhotoDto> Photos { get; set; } = [];
}
