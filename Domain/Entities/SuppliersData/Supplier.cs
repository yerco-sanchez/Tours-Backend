using Domain.Entities.Base;
using Domain.Entities.ServicesData;

using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;


namespace Domain.Entities.SuppliersData;

public class Supplier : BaseNamedEntity
{
    [Required]
    public Guid SupplierTypeId { get; set; }
    [ForeignKey(nameof(SupplierTypeId))]
    public virtual SupplierType SupplierType { get; set; } = null!;

    [Required, MaxLength(50)]
    public string TaxId { get; set; } = null!;

    [Required, MaxLength(50)]
    public string Status { get; set; } = null!;

    public virtual ICollection<SupplierContact> Contacts { get; set; } = new List<SupplierContact>();
    public virtual ICollection<TourService> Services { get; set; } = new List<TourService>();
}
