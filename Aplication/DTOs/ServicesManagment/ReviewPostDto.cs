namespace Aplication.DTOs.ServicesManagment;

public class ReviewPostDto
{
    public Guid TourServiceId { get; set; }
    public string? Comment { get; set; }
    public int Rating { get; set; }
}
