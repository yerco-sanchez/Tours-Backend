using System;
using System.Threading.Tasks;
using Aplication.DTOs.SupplierManagement;
using Domain.Constants;
using Domain.Entities.ActionResponse;
using Domain.Entities.SuppliersData;
using Domain.Interfaces.Repositories.Suppliers;

namespace Aplication.UsesCases.SupplierManagement;

public class UpdateSupplierUseCase
{
    private readonly ISupplierRepository _supplierRepo;
    private readonly ISupplierTypeRepository _supplierTypeRepo;

    public UpdateSupplierUseCase(ISupplierRepository supplierRepo, ISupplierTypeRepository supplierTypeRepo)
    {
        _supplierRepo = supplierRepo;
        _supplierTypeRepo = supplierTypeRepo;
    }

    public async Task<ActionResponse<Supplier>> ExecuteAsync(SupplierPutDto dto)
    {
        // Validar que el proveedor existe
        var supplierResponse = await _supplierRepo.GetAsync(dto.Id);
        if (!supplierResponse.WasSuccessful || supplierResponse.Result == null)
        {
            return new ActionResponse<Supplier>
            {
                WasSuccessful = false,
                Message = "Proveedor no encontrado"
            };
        }

        // Validar que el tipo de proveedor existe
        var typeResponse = await _supplierTypeRepo.GetAsync(dto.SupplierTypeId);
        if (!typeResponse.WasSuccessful || typeResponse.Result == null)
        {
            return new ActionResponse<Supplier>
            {
                WasSuccessful = false,
                Message = "Tipo de proveedor no encontrado"
            };
        }

        // Validar que el TaxId sea único (excluyendo el proveedor actual)
        var existingSuppliers = await _supplierRepo.GetAsync();
        if (existingSuppliers.WasSuccessful && existingSuppliers.Result != null)
        {
            var taxIdExists = existingSuppliers.Result.Any(s => s.TaxId == dto.TaxId && s.Id != dto.Id && s.IsActive);
            if (taxIdExists)
            {
                return new ActionResponse<Supplier>
                {
                    WasSuccessful = false,
                    Message = "Ya existe otro proveedor con este TaxId"
                };
            }
        }

        // Validar que el status sea válido
        var validStatuses = new[] { BusinessConstants.SupplierStatus.Active, BusinessConstants.SupplierStatus.Inactive, BusinessConstants.SupplierStatus.PendingApproval, BusinessConstants.SupplierStatus.Suspended };
        if (!validStatuses.Contains(dto.Status))
        {
            return new ActionResponse<Supplier>
            {
                WasSuccessful = false,
                Message = "Status de proveedor no válido"
            };
        }

        // Actualizar el proveedor
        var supplier = supplierResponse.Result;
        supplier.Name = dto.Name;
        supplier.SupplierTypeId = dto.SupplierTypeId;
        supplier.TaxId = dto.TaxId;
        supplier.Status = dto.Status;

        var result = await _supplierRepo.UpdateAsync(supplier);
        return result;
    }
}
