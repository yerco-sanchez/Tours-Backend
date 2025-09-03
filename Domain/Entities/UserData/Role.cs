using Domain.Entities.Base;
using Domain.Interfaces.Entities;
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace Domain.Entities.UserData;

public class Role : IdentityRole<Guid>, IBaseNamedEntity
{
    [Required]
    public override string Name { get; set; } = null!;

    [Required]
    public bool IsActive { get; set; } = true;

    [MaxLength(250)]
    public string? Description { get; set; }
}


