using System.ComponentModel.DataAnnotations;

namespace Domain.Interfaces.Entities;

public interface IBaseNamedEntity : IBaseEntity
{
    [Required]
    public string Name { get; set; }
}
