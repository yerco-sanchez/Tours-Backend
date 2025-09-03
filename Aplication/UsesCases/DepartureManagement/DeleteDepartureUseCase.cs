using System;
using System.Threading.Tasks;
using Aplication.Validators;
using Domain.Entities.ActionResponse;
using Domain.Entities.DeparturesData;
using Domain.Interfaces.Repositories.Departures;
using Domain.Interfaces.Repositories.ServicesData;

namespace Aplication.UsesCases.DepartureManagement;

public class DeleteDepartureUseCase
{
    private readonly IDepartureRepository _departureRepo;
    private readonly ITourServiceRepository _serviceRepo;

    public DeleteDepartureUseCase(IDepartureRepository departureRepo, ITourServiceRepository serviceRepo)
    {
        _departureRepo = departureRepo;
        _serviceRepo = serviceRepo;
    }

    public async Task<ActionResponse<bool>> ExecuteAsync(Guid departureId, string? personId)
    {
        var departureResponse = await _departureRepo.GetAsync(departureId);
        if (!departureResponse.WasSuccessful || departureResponse.Result == null)
        {
            return new ActionResponse<bool>
            {
                WasSuccessful = false,
                Message = "Salida no encontrada"
            };
        }

        var managerValidation = await personId.idManagerOfTourServiceValidator(departureResponse.Result.TourServiceId, _serviceRepo);
        if (!managerValidation.WasSuccessful)
        {
            return new ActionResponse<bool>
            {
                WasSuccessful = false,
                Message = "No tiene permisos para modificar esta salida"
            };
        }


        var deleteResult = await _departureRepo.DeleteAsync(departureId);
        return new ActionResponse<bool>
        {
            WasSuccessful = deleteResult.WasSuccessful,
            Message = deleteResult.Message,
            Result = deleteResult.WasSuccessful
        };
    }
}
