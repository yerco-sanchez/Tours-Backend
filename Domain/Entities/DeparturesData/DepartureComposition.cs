using Domain.Entities.Base;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;


namespace Domain.Entities.DeparturesData;

public class DepartureComposition : BaseEntity
{
    [Required]
    public Guid DepartureId { get; set; }
    [ForeignKey(nameof(DepartureId))]
    public virtual Departure? Departure { get; set; } = null!;

    [Required]
    public Guid SubDepartureId { get; set; }
    [ForeignKey(nameof(SubDepartureId))]
    public virtual Departure? SubDeparture { get; set; } = null!;

    [Required]
    public int DayOrder { get; set; }

    [Required]
    public TimeSpan Time { get; set; }
}
