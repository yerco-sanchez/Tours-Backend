using Domain.Interfaces.Entities;
using System.ComponentModel.DataAnnotations;

namespace Domain.Entities.Base;

public class BaseEntity : IBaseEntity
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();
    [Required]
    public bool IsActive { get; set; } = true;
}
