using Domain.Entities.Base;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;


namespace Domain.Entities.PersonalData;

public class Customer : BaseEntity
{
    [Required]
    public Guid PersonId { get; set; }
    [ForeignKey(nameof(PersonId))]
    public virtual Person? Person { get; set; } = null!;

    [MaxLength(500)]
    public string? Remarks { get; set; }
}
