using Aplication.DTOs.SupplierManagement;
using Aplication.DTOs.ServicesManagment;
using Domain.Entities.ServicesData;
using Domain.Entities.SuppliersData;

namespace Aplication.Mappers;

public static class SupplierMappers
{
    public static SupplierGetDto ToGetDto(this Supplier supplier)
    {
        return new SupplierGetDto
        {
            id = supplier.Id,
            Name = supplier.Name,
            TaxId = supplier.TaxId
        };
    }

    public static SupplierAllDataDto ToSupplierAllDataDto(this Supplier supplier)
    {
        return new SupplierAllDataDto
        {
            Id = supplier.Id,
            Name = supplier.Name,
            TaxId = supplier.TaxId,
            Status = supplier.Status,
            SupplierTypeName = supplier.SupplierType?.Name ?? string.Empty,
            Contacts = supplier.Contacts?.Select(c => c.ToSupplierContactGetDto()).ToList() ?? new List<SupplierContactGetDto>(),
            Services = supplier.Services?.Select(s => s.ToServiceBasicDto()).ToList() ?? new List<ServiceBasicDto>()
        };
    }

    public static SupplierContactGetDto ToSupplierContactGetDto(this SupplierContact contact)
    {
        return new SupplierContactGetDto
        {
            Id = contact.Id,
            PersonId = contact.PersonId,
            PersonFullName = contact.Person?.FullName ?? string.Empty,
            Position = contact.Position,
            Status = contact.Status
        };
    }

    public static ServiceBasicDto ToServiceBasicDto(this TourService service)
    {
        return new ServiceBasicDto
        {
            Id = service.Id,
            Name = service.Name,
            Description = service.Description ?? string.Empty
        };
    }

    public static Supplier ToSupplier(this SupplierPostDto dto)
    {
        return new Supplier
        {
            Name = dto.Name,
            SupplierTypeId = dto.SupplierTypeId,
            TaxId = dto.TaxId,
            Status = dto.Status
        };
    }

    public static SupplierContact ToSupplierContact(this SupplierContactPostDto dto)
    {
        return new SupplierContact
        {
            SupplierId = dto.SupplierId,
            PersonId = dto.PersonId,
            Position = dto.Position,
            Status = dto.Status
        };
    }
}
