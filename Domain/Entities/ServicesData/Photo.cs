using Domain.Entities.Base;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;


namespace Domain.Entities.ServicesData;

public class Photo : BaseEntity
{
    [Required]
    public Guid TourServiceId { get; set; }
    [ForeignKey(nameof(TourServiceId))]
    public virtual TourService TourService { get; set; } = null!;

    [Required, MaxLength(500)]
    public string Url { get; set; } = null!;

    [MaxLength(250)]
    public string? Description { get; set; }
}