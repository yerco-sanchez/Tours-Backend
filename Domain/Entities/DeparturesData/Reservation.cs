using Domain.Entities.Base;
using Domain.Entities.PersonalData;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;


namespace Domain.Entities.DeparturesData;

public class Reservation : BaseEntity
{
    [Required]
    public Guid CustomerId { get; set; }
    [ForeignKey(nameof(CustomerId))]
    public virtual Customer? Customer { get; set; } = null!;

    [Required]
    public Guid DepartureId { get; set; }
    [ForeignKey(nameof(DepartureId))]
    public virtual Departure? Departure { get; set; } = null!;

    [Required]
    public DateTime ReservationDate { get; set; }

    [Required]
    public int PeopleCount { get; set; }

    [Required, Column(TypeName = "decimal(18,2)")]
    public decimal TotalPrice { get; set; }

    [Required, MaxLength(50)]
    public string Status { get; set; } = null!;

    public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();
    public virtual ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();
}
