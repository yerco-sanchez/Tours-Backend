using System;
using System.Threading.Tasks;
using Aplication.DTOs.SupplierManagement;
using Aplication.Mappers;
using Domain.Constants;
using Domain.Entities.ActionResponse;
using Domain.Entities.SuppliersData;
using Domain.Interfaces.Repositories.PersonalData;
using Domain.Interfaces.Repositories.Suppliers;

namespace Aplication.UsesCases.SupplierManagement;

public class CreateSupplierContactUseCase
{
    private readonly ISupplierContactRepository _contactRepo;
    private readonly ISupplierRepository _supplierRepo;
    private readonly IPersonRepository _personRepo;

    public CreateSupplierContactUseCase(
        ISupplierContactRepository contactRepo,
        ISupplierRepository supplierRepo,
        IPersonRepository personRepo)
    {
        _contactRepo = contactRepo;
        _supplierRepo = supplierRepo;
        _personRepo = personRepo;
    }

    public async Task<ActionResponse<SupplierContact>> ExecuteAsync(SupplierContactPostDto dto)
    {
        // Validar que el proveedor existe
        var supplierResponse = await _supplierRepo.GetAsync(dto.SupplierId);
        if (!supplierResponse.WasSuccessful || supplierResponse.Result == null)
        {
            return new ActionResponse<SupplierContact>
            {
                WasSuccessful = false,
                Message = "Proveedor no encontrado"
            };
        }

        // Validar que la persona existe
        var personResponse = await _personRepo.GetAsync(dto.PersonId);
        if (!personResponse.WasSuccessful || personResponse.Result == null)
        {
            return new ActionResponse<SupplierContact>
            {
                WasSuccessful = false,
                Message = "Persona no encontrada"
            };
        }

        // Validar que la posición sea válida
        var validPositions = new[] { BusinessConstants.ContactPosition.Manager, BusinessConstants.ContactPosition.Contact };
        if (!validPositions.Contains(dto.Position))
        {
            return new ActionResponse<SupplierContact>
            {
                WasSuccessful = false,
                Message = "Posición de contacto no válida"
            };
        }

        // Validar que el status sea válido
        var validStatuses = new[] { BusinessConstants.ContactStatus.Active, BusinessConstants.ContactStatus.Inactive };
        if (!validStatuses.Contains(dto.Status))
        {
            return new ActionResponse<SupplierContact>
            {
                WasSuccessful = false,
                Message = "Status de contacto no válido"
            };
        }

        // Crear el contacto usando el mapeador
        var contact = dto.ToSupplierContact();
        var result = await _contactRepo.AddAsync(contact);
        return result;
    }
}
