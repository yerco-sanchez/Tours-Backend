using Domain.Entities.SuppliersData;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Aplication.DTOs.ServicesManagment;

public class SupplierGetDto
{
    public Guid id { get; set; }
    public string Name { get; set; } = null!;
    public string TaxId { get; set; } = null!;
}
