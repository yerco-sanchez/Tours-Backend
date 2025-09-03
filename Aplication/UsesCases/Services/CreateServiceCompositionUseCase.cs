using Aplication.DTOs.Services;
using Domain.Entities.ActionResponse;
using Domain.Entities.ServicesData;
using Domain.Interfaces.Repositories.ServicesData;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aplication.UsesCases.Services;

public class CreateServiceCompositionUseCase
{
    private readonly IServiceCompositionRepository _compositionRepo;
    private readonly ITourServiceRepository _serviceRepo;

    public CreateServiceCompositionUseCase(
        IServiceCompositionRepository compositionRepo,
        ITourServiceRepository serviceRepo)
    {
        _compositionRepo = compositionRepo;
        _serviceRepo = serviceRepo;
    }

    public async Task<ActionResponse<ServiceComposition>> ExecuteAsync(CreateServiceCompositionDto dto)
    {
        // Validar servicios
        var parentResponse = await _serviceRepo.GetAsync(dto.ServiceId);
        if (!parentResponse.WasSuccessful)
            return new ActionResponse<ServiceComposition>
            {
                WasSuccessful = false,
                Message = "Servicio padre no encontrado"
            };

        var subResponse = await _serviceRepo.GetAsync(dto.SubserviceId);
        if (!subResponse.WasSuccessful)
            return new ActionResponse<ServiceComposition>
            {
                WasSuccessful = false,
                Message = "Servicio hijo no encontrado"
            };

        var composition = new ServiceComposition
        {
            ServiceId = dto.ServiceId,
            SubserviceId = dto.SubserviceId,
            DayOrder = dto.DayOrder,
            Order = dto.Order
        };

        return await _compositionRepo.AddAsync(composition);
    }
}
