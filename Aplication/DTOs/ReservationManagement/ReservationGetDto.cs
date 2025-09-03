using System;
using System.Collections.Generic;

namespace Aplication.DTOs.ReservationManagement;

public class ReservationGetDto
{
    public Guid ReservationId { get; set; }
    public Guid CustomerId { get; set; }
    public string CustomerFullName { get; set; } = null!;
    public DateTime ReservationDate { get; set; }
    public int PeopleCount { get; set; }
    public decimal TotalPrice { get; set; }
    public string Status { get; set; } = null!;
    public List<PaymentGetDto> Payments { get; set; } = new();
}
