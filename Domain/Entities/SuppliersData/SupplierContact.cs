using Domain.Entities.Base;
using Domain.Entities.PersonalData;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;


namespace Domain.Entities.SuppliersData;

public class SupplierContact : BaseEntity
{
    [Required]
    public Guid SupplierId { get; set; }
    [ForeignKey(nameof(SupplierId))]
    public virtual Supplier? Supplier { get; set; }

    [Required]
    public Guid PersonId { get; set; }
    [ForeignKey(nameof(PersonId))]
    public virtual Person? Person { get; set; }

    [Required, MaxLength(100)]
    public string Position { get; set; } = null!;

    [Required, MaxLength(50)]
    public string Status { get; set; } = null!;
}

