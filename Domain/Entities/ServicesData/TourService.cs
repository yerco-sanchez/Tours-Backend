using Domain.Entities.Base;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using Domain.Entities.SuppliersData;
using Domain.Entities.DeparturesData;


namespace Domain.Entities.ServicesData;

public class TourService : BaseNamedEntity
{
    [Required]
    public Guid TourServiceTypeId { get; set; }
    [ForeignKey(nameof(TourServiceTypeId))]
    public virtual TourServiceType TourServiceType { get; set; } = null!;

    [Required]
    public Guid SupplierId { get; set; }
    [ForeignKey(nameof(SupplierId))]
    public virtual Supplier Supplier { get; set; } = null!;
    [MaxLength(500)]
    public string? Description { get; set; }
    [MaxLength(200)]
    public string? Location { get; set; }

    public virtual ICollection<Photo> Photos { get; set; } = new List<Photo>();
    public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();
    public virtual ICollection<ServiceComposition> ServiceCompositions { get; set; } = new List<ServiceComposition>();
    public virtual ICollection<Departure> Departures { get; set; } = new List<Departure>();
}