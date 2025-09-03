using Domain.Entities.Base;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Domain.Entities.PersonalData;

public class Phone : BaseEntity
{
    [Required]
    public Guid PersonId { get; set; }
    [ForeignKey(nameof(PersonId))]
    public virtual Person Person { get; set; } = null!;

    [Required, MaxLength(20)]
    public string PhoneNumber { get; set; } = null!;
}
