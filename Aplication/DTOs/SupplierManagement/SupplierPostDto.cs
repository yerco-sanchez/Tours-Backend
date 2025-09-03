using System;
using System.ComponentModel.DataAnnotations;

namespace Aplication.DTOs.SupplierManagement;

public class SupplierPostDto
{
    [Required]
    public string Name { get; set; } = null!;
    
    [Required]
    public Guid SupplierTypeId { get; set; }
    
    [Required, MaxLength(50)]
    public string TaxId { get; set; } = null!;
    
    [Required]
    public string Status { get; set; } = null!;
}
