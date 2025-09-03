using Aplication.DTOs.DepartureManagement;
using Aplication.Validators;
using Domain.Constants;
using Domain.Entities.ActionResponse;
using Domain.Entities.DeparturesData;
using Domain.Entities.ServicesData;
using Domain.Interfaces.Repositories.Departures;
using Domain.Interfaces.Repositories.Generics;
using Domain.Interfaces.Repositories.ServicesData;

namespace Aplication.UsesCases.DepartureManagement;

public class CreateDepartureUseCase
{
    private readonly IDepartureRepository _departureRepo;
    private readonly ITourServiceRepository  _serviceRepo;
    private readonly IDepartureCompositionRepository _departureCompositionRepo;

    public CreateDepartureUseCase(
        IDepartureRepository departureRepo,
        ITourServiceRepository serviceRepo,
        IDepartureCompositionRepository departureCompositionRepo)
    {
        _departureRepo = departureRepo;
        _serviceRepo = serviceRepo;
        _departureCompositionRepo = departureCompositionRepo;
    }

    public async Task<ActionResponse<Departure>> ExecuteAsync(CreateDepartureDto dto, string? personId)
    {
        // Validar servicio existe
        var serviceResponse = await _serviceRepo.GetAsync(dto.TourServiceId);
        if (!serviceResponse.WasSuccessful)
            return new ActionResponse<Departure>
            {
                WasSuccessful = false,
                Message = "Servicio no encontrado",
                ResultCode = ResultCode.NotFound
            };

        // Validar fechas
        if (dto.StartDate >= dto.EndDate)
            return new ActionResponse<Departure>
            {
                WasSuccessful = false,
                Message = "La fecha de inicio debe ser anterior a la fecha de fin"
            };

        if (dto.StartDate <= DateTime.UtcNow)
            return new ActionResponse<Departure>
            {
                WasSuccessful = false,
                Message = "La fecha de inicio debe ser futura"
            };

        // Validar capacidades de salidas hijas si las hay
        if (dto.SubDepartures?.Any() == true)
        {
            var validationResult = await ValidateSubDepartureCapacitiesAsync(dto.SubDepartures, dto.MaxCapacity);
            if (!validationResult.WasSuccessful)
                return new ActionResponse<Departure>
                {
                    WasSuccessful = false,
                    Message = validationResult.Message
                };
        }

        var managerValidation = await personId.idManagerOfTourServiceValidator(dto.TourServiceId, _serviceRepo);
        
        if (!managerValidation.WasSuccessful)
        {
            return new ActionResponse<Departure>
            {
                WasSuccessful = false,
                Message = "No tiene permisos para crear una salida de este servicio."
            };
        }


        // Crear salida principal
        var departure = new Departure
        {
            TourServiceId = dto.TourServiceId,
            StartDate = dto.StartDate,
            EndDate = dto.EndDate,
            MaxCapacity = dto.MaxCapacity,
            Price = dto.Price,
            Status = BusinessConstants.DepartureStatus.Available
        };

        var result = await _departureRepo.AddAsync(departure);
        if (!result.WasSuccessful)
            return result;

        // Crear composiciones si las hay
        if (dto.SubDepartures?.Any() == true)
        {
            await CreateDepartureCompositionsAsync(result.Result!.Id, dto.SubDepartures);
        }

        return result;
    }

    private async Task<ActionResponse<bool>> ValidateSubDepartureCapacitiesAsync(List<SubDepartureDto> subDepartures, int mainCapacity)
    {
        foreach (var subDto in subDepartures)
        {
            var subDepartureResponse = await _departureRepo.GetAsync(subDto.SubDepartureId);
            if (!subDepartureResponse.WasSuccessful)
                return new ActionResponse<bool>
                {
                    WasSuccessful = false,
                    Message = $"Salida hija {subDto.SubDepartureId} no encontrada"
                };

            var subDeparture = subDepartureResponse.Result!;
            if (subDeparture.MaxCapacity < mainCapacity)
                return new ActionResponse<bool>
                {
                    WasSuccessful = false,
                    Message = $"La capacidad de la salida hija ({subDeparture.MaxCapacity}) debe ser igual o mayor a la principal ({mainCapacity})"
                };
        }

        return new ActionResponse<bool> { WasSuccessful = true, Result = true };
    }

    private async Task CreateDepartureCompositionsAsync(Guid mainDepartureId, List<SubDepartureDto> subDepartures)
    {
        foreach (var subDto in subDepartures)
        {
            var composition = new DepartureComposition
            {
                DepartureId = mainDepartureId,
                SubDepartureId = subDto.SubDepartureId,
                DayOrder = subDto.DayOrder,
                Time = subDto.Time
            };

            await _departureCompositionRepo.AddAsync(composition);
        }
    }
}