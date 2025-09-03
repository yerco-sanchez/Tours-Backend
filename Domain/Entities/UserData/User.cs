using Domain.Entities.Base;
using Domain.Entities.PersonalData;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Data;
using Domain.Interfaces.Entities;
using Microsoft.AspNetCore.Identity;

namespace Domain.Entities.UserData;

public class User : IdentityUser<Guid>, IBaseEntity
{

    [Required]
    public bool IsActive { get; set; } = true;

    [Required]
    public Guid PersonId { get; set; }
    [ForeignKey(nameof(PersonId))]
    public virtual Person Person { get; set; } = null!;

}