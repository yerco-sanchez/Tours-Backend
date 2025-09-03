using Domain.Entities.Base;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Domain.Entities.PersonalData;

public class Email : BaseEntity
{
    [Required]
    public Guid PersonId { get; set; }
    [ForeignKey(nameof(PersonId))]
    public virtual Person? Person { get; set; } = null!;

    [Required, EmailAddress, MaxLength(200)]
    public string EmailAddress { get; set; } = null!;
}
