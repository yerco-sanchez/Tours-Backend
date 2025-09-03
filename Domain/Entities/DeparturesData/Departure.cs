using Domain.Entities.Base;
using Domain.Entities.ServicesData;

using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;


namespace Domain.Entities.DeparturesData;

public class Departure : BaseEntity
{
    [Required]
    public Guid TourServiceId { get; set; }
    [ForeignKey(nameof(TourServiceId))]
    public virtual TourService? TourService { get; set; } = null!;

    [Required]
    public DateTime StartDate { get; set; }

    [Required]
    public DateTime EndDate { get; set; }

    [Required]
    public int MaxCapacity { get; set; }

    [Required, Column(TypeName = "decimal(18,2)")]
    public decimal Price { get; set; }

    [Required, MaxLength(50)]
    public string Status { get; set; } = null!;

    public virtual ICollection<Reservation>? Reservations { get; set; } = new List<Reservation>();
    public virtual ICollection<DepartureComposition>? DepartureCompositions { get; set; } = new List<DepartureComposition>();
}
