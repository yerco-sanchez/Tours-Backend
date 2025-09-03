using System;
using System.Collections.Generic;

namespace Aplication.DTOs.SupplierManagement;

public class SupplierAllDataDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = null!;
    public string TaxId { get; set; } = null!;
    public string Status { get; set; } = null!;
    public string SupplierTypeName { get; set; } = null!;
    public List<SupplierContactGetDto> Contacts { get; set; } = new();
    public List<ServiceBasicDto> Services { get; set; } = new();
}

public class SupplierContactGetDto
{
    public Guid Id { get; set; }
    public Guid PersonId { get; set; }
    public string PersonFullName { get; set; } = null!;
    public string Position { get; set; } = null!;
    public string Status { get; set; } = null!;
}
