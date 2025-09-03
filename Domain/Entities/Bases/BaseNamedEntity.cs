
using Domain.Interfaces.Entities;
using System.ComponentModel.DataAnnotations;

namespace Domain.Entities.Base;

public class BaseNamedEntity : BaseEntity, IBaseNamedEntity
{
    [Required]
    public string Name { get; set; } = null!;
}
