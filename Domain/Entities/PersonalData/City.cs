using Domain.Entities.Base;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Domain.Entities.PersonalData;

public class City : BaseNamedEntity
{
    [Required]
    public Guid CountryId { get; set; }
    [ForeignKey(nameof(CountryId))]
    public virtual Country? Country { get; set; } = null!;

    public virtual ICollection<Address> Addresses { get; set; } = new List<Address>();
}
