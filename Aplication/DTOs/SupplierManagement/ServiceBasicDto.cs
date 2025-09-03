using System;

namespace Aplication.DTOs.SupplierManagement;


public class ServiceBasicDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = null!;
    public string Description { get; set; } = null!;
}
