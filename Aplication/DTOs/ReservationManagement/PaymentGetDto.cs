namespace Aplication.DTOs.ReservationManagement;

public class PaymentGetDto
{
    public Guid PaymentId { get; set; }
    public DateTime Date { get; set; }
    public decimal Amount { get; set; }
    public string? Concept { get; set; }
    public string? ReceiptUri { get; set; }
    public string Status { get; set; } = null!;
}
