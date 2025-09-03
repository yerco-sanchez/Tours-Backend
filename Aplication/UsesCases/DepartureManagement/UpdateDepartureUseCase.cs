using System;
using System.Threading.Tasks;
using Aplication.DTOs.DepartureManagement;
using Domain.Entities.ActionResponse;
using Domain.Entities.DeparturesData;
using Domain.Interfaces.Repositories.Departures;
using Domain.Interfaces.Repositories.ServicesData;
using Aplication.Validators;

namespace Aplication.UsesCases.DepartureManagement;

public class UpdateDepartureUseCase
{
    private readonly IDepartureRepository _departureRepo;
    private readonly ITourServiceRepository _serviceRepo;

    public UpdateDepartureUseCase(IDepartureRepository departureRepo, ITourServiceRepository serviceRepo)
    {
        _departureRepo = departureRepo;
        _serviceRepo = serviceRepo;
    }

    public async Task<ActionResponse<Departure>> ExecuteAsync(DeparturePutDto dto, string? personId)
    {
        var departureResponse = await _departureRepo.GetAsync(dto.DepartureId);
        if (!departureResponse.WasSuccessful || departureResponse.Result == null)
        {
            return new ActionResponse<Departure>
            {
                WasSuccessful = false,
                Message = "Salida no encontrada"
            };
        }
        var departure = departureResponse.Result;

        // Validar que el usuario sea Encargado del servicio
        var managerValidation = await personId.idManagerOfTourServiceValidator(departure.TourServiceId, _serviceRepo);
        if (!managerValidation.WasSuccessful)
        {
            return new ActionResponse<Departure>
            {
                WasSuccessful = false,
                Message = "No tiene permisos para modificar esta salida"
            };
        }

        departure.StartDate = dto.StartDate;
        departure.EndDate = dto.EndDate;
        departure.MaxCapacity = dto.MaxCapacity;
        departure.Price = dto.Price;
        departure.Status = dto.Status;
        // Aquí podrías actualizar SubDepartures si tu modelo lo soporta
        var updateResult = await _departureRepo.UpdateAsync(departure);
        return updateResult;
    }
}
