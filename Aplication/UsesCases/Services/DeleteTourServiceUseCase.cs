using Domain.Entities.ActionResponse;
using Domain.Interfaces.Repositories.ServicesData;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aplication.UsesCases.Services;

public class DeleteTourServiceUseCase
{
    private readonly ITourServiceRepository _serviceRepo;

    public DeleteTourServiceUseCase(ITourServiceRepository serviceRepo)
    {
        _serviceRepo = serviceRepo;
    }

    public async Task<ActionResponse<bool>> ExecuteAsync(Guid serviceId)
    {
        var serviceResponse = await _serviceRepo.GetAsync(serviceId);
        if (!serviceResponse.WasSuccessful)
            return new ActionResponse<bool>
            {
                WasSuccessful = false,
                Message = "Servicio no encontrado"
            };

        // TODO: Validar que no tenga salidas activas ni reservas confirmadas

        var deleted = await _serviceRepo.DeleteAsync(serviceId);
        return new ActionResponse<bool>
        {
            WasSuccessful = deleted.WasSuccessful,
            Message = deleted.Message,
            Result = deleted.WasSuccessful
        };
    }
}
