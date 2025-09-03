using Domain.Entities.Base;
using Domain.Entities.PersonalData;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;


namespace Domain.Entities.ServicesData;

public class Review : BaseEntity
{
    [Required]
    public Guid PersonId { get; set; }
    [ForeignKey(nameof(PersonId))]
    public virtual Person? Person { get; set; }

    [Required]
    public Guid TourServiceId { get; set; }
    [ForeignKey(nameof(TourServiceId))]
    public virtual TourService? TourService { get; set; }

    [MaxLength(1000)]
    public string? Comment { get; set; }

    [Required]
    public DateTime ReviewDate { get; set; } = DateTime.Now;

    [Range(1, 5, ErrorMessage = "La calificación del servicio debe ser un valor numérico entre 1 y 5")]
    public int Rating { get; set; }
}
