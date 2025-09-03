

namespace Aplication.DTOs.ReservationManagement;

public class CreateReservationDto
{
    public Guid DepartureId { get; set; }
    public int PeopleCount { get; set; }
}
