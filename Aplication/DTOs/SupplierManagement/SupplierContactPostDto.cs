using System;
using System.ComponentModel.DataAnnotations;

namespace Aplication.DTOs.SupplierManagement;

public class SupplierContactPostDto
{
    [Required]
    public Guid SupplierId { get; set; }
    
    [Required]
    public Guid PersonId { get; set; }
    
    [Required, MaxLength(100)]
    public string Position { get; set; } = null!;
    
    [Required]
    public string Status { get; set; } = null!;
}
