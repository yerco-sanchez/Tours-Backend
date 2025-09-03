using System;
using System.Threading.Tasks;
using Domain.Entities.ActionResponse;
using Domain.Interfaces.Repositories.Suppliers;

namespace Aplication.UsesCases.SupplierManagement;

public class DeleteSupplierUseCase
{
    private readonly ISupplierRepository _supplierRepo;

    public DeleteSupplierUseCase(ISupplierRepository supplierRepo)
    {
        _supplierRepo = supplierRepo;
    }

    public async Task<ActionResponse<bool>> ExecuteAsync(Guid supplierId)
    {
        // Validar que el proveedor existe
        var supplierResponse = await _supplierRepo.GetAsync(supplierId);
        if (!supplierResponse.WasSuccessful || supplierResponse.Result == null)
        {
            return new ActionResponse<bool>
            {
                WasSuccessful = false,
                Message = "Proveedor no encontrado"
            };
        }

        var supplier = supplierResponse.Result;

        // Validar que no tenga servicios activos
        if (supplier.Services != null && supplier.Services.Any(s => s.IsActive))
        {
            return new ActionResponse<bool>
            {
                WasSuccessful = false,
                Message = "No se puede eliminar un proveedor que tiene servicios activos"
            };
        }

        // Realizar soft delete
        var deleteResult = await _supplierRepo.DeleteAsync(supplierId);
        return new ActionResponse<bool>
        {
            WasSuccessful = deleteResult.WasSuccessful,
            Message = deleteResult.Message,
            Result = deleteResult.WasSuccessful
        };
    }
}
