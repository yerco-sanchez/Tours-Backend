using System;
using System.Collections.Generic;
using Aplication.DTOs.ReservationManagement;

namespace Aplication.DTOs.DepartureManagement;

public class DepartureGetDto
{
    public Guid DepartureId { get; set; }
    public Guid TourServiceId { get; set; }
    public string ServiceName { get; set; } = null!;
    public string Location { get; set; } = null!;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int MaxCapacity { get; set; }
    public decimal Price { get; set; }
    public string Status { get; set; } = null!;
    public List<ReservationGetDto> Reservations { get; set; } = new();
}
