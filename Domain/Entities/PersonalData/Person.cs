using Domain.Entities.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Net;
using System.Numerics;

namespace Domain.Entities.PersonalData;

public class Person : BaseEntity
{
    [MaxLength(50)]
    public string? IdentificationDocument { get; set; }

    [Required, MaxLength(100)]
    public string FirstNames { get; set; } = null!;

    [MaxLength(100)]
    public string? PaternalLastName { get; set; }

    [Required, MaxLength(100)]
    public string MaternalLastName { get; set; } = null!;

    public DateTime? DateOfBirth { get; set; }

    [MaxLength(20)]
    [RegularExpression("^(Masculino|Femenino|Otro)?$",
    ErrorMessage = "El género debe ser Masculino, Femenino, Otro o vacío.")]
    public string? Gender { get; set; }

    public virtual ICollection<Phone> Phones { get; set; } = new List<Phone>();
    public virtual ICollection<Email> Emails { get; set; } = new List<Email>();
    public virtual ICollection<Address> Addresses { get; set; } = new List<Address>();

    [NotMapped]
    public string FullName =>
        $"{FirstNames} {PaternalLastName} {MaternalLastName}".Trim();
}
