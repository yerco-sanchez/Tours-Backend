using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Aplication.DTOs.SupplierManagement;
using Aplication.Mappers;
using Domain.Entities.ActionResponse;
using Domain.Interfaces.Repositories.Suppliers;

namespace Aplication.UsesCases.SupplierManagement;

public class GetSuppliersUseCase
{
    private readonly ISupplierRepository _supplierRepo;

    public GetSuppliersUseCase(ISupplierRepository supplierRepo)
    {
        _supplierRepo = supplierRepo;
    }

    public async Task<ActionResponse<List<SupplierAllDataDto>>> ExecuteAsync()
    {
        var suppliersResponse = await _supplierRepo.GetAsync();
        if (!suppliersResponse.WasSuccessful || suppliersResponse.Result == null)
        {
            return new ActionResponse<List<SupplierAllDataDto>>
            {
                WasSuccessful = false,
                Message = "Error al obtener los proveedores"
            };
        }

        var suppliers = suppliersResponse.Result.Where(s => s.IsActive).ToList();
        var supplierDtos = suppliers.Select(s => s.ToSupplierAllDataDto()).ToList();

        return new ActionResponse<List<SupplierAllDataDto>>
        {
            WasSuccessful = true,
            Result = supplierDtos
        };
    }
}
