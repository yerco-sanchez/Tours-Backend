using System;
using System.ComponentModel.DataAnnotations;

namespace Aplication.DTOs.SupplierManagement;

public class SupplierContactPutDto
{
    [Required]
    public Guid Id { get; set; }
    
    [Required, MaxLength(100)]
    public string Position { get; set; } = null!;
    
    [Required]
    public string Status { get; set; } = null!;
}
