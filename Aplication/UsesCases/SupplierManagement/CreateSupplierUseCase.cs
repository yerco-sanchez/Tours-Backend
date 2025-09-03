using System;
using System.Threading.Tasks;
using Aplication.DTOs.SupplierManagement;
using Aplication.Mappers;
using Domain.Constants;
using Domain.Entities.ActionResponse;
using Domain.Entities.SuppliersData;
using Domain.Interfaces.Repositories.Suppliers;

namespace Aplication.UsesCases.SupplierManagement;

public class CreateSupplierUseCase
{
    private readonly ISupplierRepository _supplierRepo;
    private readonly ISupplierTypeRepository _supplierTypeRepo;

    public CreateSupplierUseCase(ISupplierRepository supplierRepo, ISupplierTypeRepository supplierTypeRepo)
    {
        _supplierRepo = supplierRepo;
        _supplierTypeRepo = supplierTypeRepo;
    }

    public async Task<ActionResponse<Supplier>> ExecuteAsync(SupplierPostDto dto)
    {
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

        // Validar que el TaxId sea único
        var existingSuppliers = await _supplierRepo.GetAsync();
        if (existingSuppliers.WasSuccessful && existingSuppliers.Result != null)
        {
            var taxIdExists = existingSuppliers.Result.Any(s => s.TaxId == dto.TaxId && s.IsActive);
            if (taxIdExists)
            {
                return new ActionResponse<Supplier>
                {
                    WasSuccessful = false,
                    Message = "Ya existe un proveedor con este TaxId"
                };
            }
        }

        // Validar que el status sea válido
        var validStatuses = new[] { BusinessConstants.SupplierStatus.Active, BusinessConstants.SupplierStatus.Inactive, BusinessConstants.SupplierStatus.PendingApproval };
        if (!validStatuses.Contains(dto.Status))
        {
            return new ActionResponse<Supplier>
            {
                WasSuccessful = false,
                Message = "Status de proveedor no válido"
            };
        }

        // Crear el proveedor usando el mapeador
        var supplier = dto.ToSupplier();
        var result = await _supplierRepo.AddAsync(supplier);
        return result;
    }
}
