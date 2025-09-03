using System;
using System.Threading.Tasks;
using Domain.Entities.ActionResponse;
using Domain.Interfaces.Repositories.Suppliers;

namespace Aplication.UsesCases.SupplierManagement;

public class DeleteSupplierContactUseCase
{
    private readonly ISupplierContactRepository _contactRepo;

    public DeleteSupplierContactUseCase(ISupplierContactRepository contactRepo)
    {
        _contactRepo = contactRepo;
    }

    public async Task<ActionResponse<bool>> ExecuteAsync(Guid contactId)
    {
        // Validar que el contacto existe
        var contactResponse = await _contactRepo.GetAsync(contactId);
        if (!contactResponse.WasSuccessful || contactResponse.Result == null)
        {
            return new ActionResponse<bool>
            {
                WasSuccessful = false,
                Message = "Contacto no encontrado"
            };
        }

        // Realizar soft delete
        var deleteResult = await _contactRepo.DeleteAsync(contactId);
        return new ActionResponse<bool>
        {
            WasSuccessful = deleteResult.WasSuccessful,
            Message = deleteResult.Message,
            Result = deleteResult.WasSuccessful
        };
    }
}
