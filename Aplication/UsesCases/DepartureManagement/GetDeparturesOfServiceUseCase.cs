using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Aplication.DTOs.DepartureManagement;
using Aplication.DTOs.ReservationManagement;
using Domain.Entities.ActionResponse;
using Domain.Interfaces.Repositories.Departures;
using Domain.Interfaces.Repositories.ServicesData;
using Aplication.Mappers;

namespace Aplication.UsesCases.DepartureManagement;

public class GetDeparturesOfServiceUseCase
{
    private readonly IDepartureRepository _departureRepo;
    private readonly ITourServiceRepository _serviceRepo;

    public GetDeparturesOfServiceUseCase(IDepartureRepository departureRepo, ITourServiceRepository serviceRepo)
    {
        _departureRepo = departureRepo;
        _serviceRepo = serviceRepo;
    }

    public async Task<ActionResponse<List<DepartureGetDto>>> ExecuteAsync(Guid tourServiceId)
    {
        // Obtener el servicio para la ubicación y nombre
        var serviceResponse = await _serviceRepo.GetAsync(tourServiceId);
        if (!serviceResponse.WasSuccessful || serviceResponse.Result == null)
        {
            return new ActionResponse<List<DepartureGetDto>>
            {
                WasSuccessful = false,
                Message = "Servicio no encontrado"
            };
        }
        var service = serviceResponse.Result;

        // Obtener las salidas del servicio
        var departuresResponse = await _departureRepo.GetDeparturesByServiceIdAsync(tourServiceId);
        if (!departuresResponse.WasSuccessful || departuresResponse.Result == null)
        {
            return new ActionResponse<List<DepartureGetDto>>
            {
                WasSuccessful = false,
                Message = "No se encontraron salidas para el servicio"
            };
        }

        var departures = departuresResponse.Result;
        var departureDtos = departures.Select(dep => dep.ToDepartureGetDto()).ToList();

        return new ActionResponse<List<DepartureGetDto>>
        {
            WasSuccessful = true,
            Result = departureDtos
        };
    }
}
