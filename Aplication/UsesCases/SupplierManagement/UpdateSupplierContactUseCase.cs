using System;
using System.Threading.Tasks;
using Aplication.DTOs.SupplierManagement;
using Domain.Constants;
using Domain.Entities.ActionResponse;
using Domain.Entities.SuppliersData;
using Domain.Interfaces.Repositories.Suppliers;

namespace Aplication.UsesCases.SupplierManagement;

public class UpdateSupplierContactUseCase
{
    private readonly ISupplierContactRepository _contactRepo;

    public UpdateSupplierContactUseCase(ISupplierContactRepository contactRepo)
    {
        _contactRepo = contactRepo;
    }

    public async Task<ActionResponse<SupplierContact>> ExecuteAsync(SupplierContactPutDto dto)
    {
        // Validar que el contacto existe
        var contactResponse = await _contactRepo.GetAsync(dto.Id);
        if (!contactResponse.WasSuccessful || contactResponse.Result == null)
        {
            return new ActionResponse<SupplierContact>
            {
                WasSuccessful = false,
                Message = "Contacto no encontrado"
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

        // Actualizar el contacto
        var contact = contactResponse.Result;
        contact.Position = dto.Position;
        contact.Status = dto.Status;

        var result = await _contactRepo.UpdateAsync(contact);
        return result;
    }
}
