using System.ComponentModel.DataAnnotations;

namespace Domain.Interfaces.Entities;

public interface IBaseEntity
{
    [Key]
    public Guid Id { get; set; }
    [Required]
    public bool IsActive { get; set; }
}
