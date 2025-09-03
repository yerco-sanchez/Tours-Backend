namespace Aplication.DTOs.ReservationManagement;

public class ReservationDto
{
    public Guid ReservationId { get; set; }
    public string Status { get; set; }
    public int PeopleCount { get; set; }
}
