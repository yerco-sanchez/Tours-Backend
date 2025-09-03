using Domain.Entities.Base;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Domain.Entities.PersonalData;

public class Address : BaseEntity
{
    [Required]
    public Guid PersonId { get; set; }
    [ForeignKey(nameof(PersonId))]
    public virtual Person? Person { get; set; } = null!;

    [Required]
    public Guid CityId { get; set; }
    [ForeignKey(nameof(CityId))]
    public virtual City? City { get; set; } = null!;

    [Required, MaxLength(250)]
    public string AddressLine { get; set; } = null!;
}