using System;
using System.Collections.Generic;

namespace Aplication.DTOs.DepartureManagement;

public class DeparturePutDto
{
    public Guid DepartureId { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int MaxCapacity { get; set; }
    public decimal Price { get; set; }
    public string Status { get; set; } = null!;
    public List<SubDepartureDto>? SubDepartures { get; set; }
}
