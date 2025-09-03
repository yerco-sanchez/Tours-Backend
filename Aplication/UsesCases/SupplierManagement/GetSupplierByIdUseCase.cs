using System;
using System.Threading.Tasks;
using Aplication.DTOs.SupplierManagement;
using Aplication.Mappers;
using Domain.Entities.ActionResponse;
using Domain.Interfaces.Repositories.Suppliers;

namespace Aplication.UsesCases.SupplierManagement;

public class GetSupplierByIdUseCase
{
    private readonly ISupplierRepository _supplierRepo;

    public GetSupplierByIdUseCase(ISupplierRepository supplierRepo)
    {
        _supplierRepo = supplierRepo;
    }

    public async Task<ActionResponse<SupplierAllDataDto>> ExecuteAsync(Guid supplierId)
    {
        var supplierResponse = await _supplierRepo.GetAsync(supplierId);
        if (!supplierResponse.WasSuccessful || supplierResponse.Result == null)
        {
            return new ActionResponse<SupplierAllDataDto>
            {
                WasSuccessful = false,
                Message = "Proveedor no encontrado"
            };
        }

        var supplier = supplierResponse.Result;
        var supplierDto = supplier.ToSupplierAllDataDto();

        return new ActionResponse<SupplierAllDataDto>
        {
            WasSuccessful = true,
            Result = supplierDto
        };
    }
}
