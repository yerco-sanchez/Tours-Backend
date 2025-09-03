using Domain.Entities.Base;
using System.ComponentModel.DataAnnotations;

namespace Domain.Entities.ServicesData;

public class TourServiceType : BaseNamedEntity
{
    [MaxLength(250)]
    public string? Description { get; set; }

    public virtual ICollection<TourService> Services { get; set; } = new List<TourService>();
}