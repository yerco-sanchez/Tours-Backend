namespace Aplication.DTOs.DepartureManagement;

public class CreateDepartureDto
{
    public Guid TourServiceId { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int MaxCapacity { get; set; }
    public decimal Price { get; set; }
    public List<SubDepartureDto>? SubDepartures { get; set; }
}
