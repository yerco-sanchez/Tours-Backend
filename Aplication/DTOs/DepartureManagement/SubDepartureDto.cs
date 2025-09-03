namespace Aplication.DTOs.DepartureManagement;

public class SubDepartureDto
{
    public Guid SubDepartureId { get; set; }
    public int DayOrder { get; set; }
    public TimeSpan Time { get; set; }
}
