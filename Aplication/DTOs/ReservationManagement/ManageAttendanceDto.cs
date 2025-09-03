

namespace Aplication.DTOs.ReservationManagement;

public class ManageAttendanceDto
{
    public Guid ReservationId { get; set; }
    public bool Attended { get; set; }
}
