using Domain.Entities.Base;

using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;


namespace Domain.Entities.DeparturesData;

public class Payment : BaseEntity
{
    [Required]
    public Guid ReservationId { get; set; }
    [ForeignKey(nameof(ReservationId))]
    public virtual Reservation Reservation { get; set; } = null!;

    [Required]
    public DateTime Date { get; set; }

    [MaxLength(100)]
    public string? BackupIdentifier { get; set; }

    [MaxLength(500)]
    public string? ReceiptUri { get; set; }

    [Required, Column(TypeName = "decimal(18,2)")]
    public decimal Amount { get; set; }

    [MaxLength(200)]
    public string? Concept { get; set; }

    [Required, MaxLength(50)]
    public string Status { get; set; } = null!;
}
