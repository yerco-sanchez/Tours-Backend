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

public class UpdateTourServiceUseCase
{
    private readonly ITourServiceRepository _serviceRepo;

    public UpdateTourServiceUseCase(ITourServiceRepository serviceRepo)
    {
        _serviceRepo = serviceRepo;
    }

    public async Task<ActionResponse<TourService>> ExecuteAsync(UpdateTourServiceDto dto)
    {
        var serviceResponse = await _serviceRepo.GetAsync(dto.Id);
        if (!serviceResponse.WasSuccessful)
            return new ActionResponse<TourService>
            {
                WasSuccessful = false,
                Message = "Servicio no encontrado"
            };

        var service = serviceResponse.Result!;
        if (dto.Description != null)
            service.Description = dto.Description;
        if (dto.Location != null)
            service.Location = dto.Location;
        if (dto.TourServiceTypeId.HasValue)
            service.TourServiceTypeId = dto.TourServiceTypeId.Value;

        return await _serviceRepo.UpdateAsync(service);
    }
}
