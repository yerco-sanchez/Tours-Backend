using Domain.Entities.Base;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;


namespace Domain.Entities.ServicesData;

public class ServiceComposition : BaseEntity
{
    [Required]
    public Guid ServiceId { get; set; }
    [ForeignKey(nameof(ServiceId))]
    public virtual TourService Service { get; set; } = null!;

    [Required]
    public Guid SubserviceId { get; set; }
    [ForeignKey(nameof(SubserviceId))]
    public virtual TourService Subservice { get; set; } = null!;

    [Required]
    public int DayOrder { get; set; }

    [Required]
    public int Order { get; set; }
}
