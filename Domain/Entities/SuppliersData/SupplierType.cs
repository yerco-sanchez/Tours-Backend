using Domain.Entities.Base;

using System.ComponentModel.DataAnnotations;


namespace Domain.Entities.SuppliersData;

public class SupplierType : BaseNamedEntity
{
    [MaxLength(250)]
    public string? Description { get; set; }

    public virtual ICollection<Supplier> Suppliers { get; set; } = new List<Supplier>();
}
