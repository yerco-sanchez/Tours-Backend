using Aplication.DTOs.Services;
using Aplication.DTOs.ServicesManagment;
using Aplication.Interfaces.UnitsOfWork;
using Aplication.Mappers;
using Aplication.ServicesInterfaces;
using Aplication.Validators;
using Domain.Constants;
using Domain.Entities.ActionResponse;
using Domain.Entities.ServicesData;
using Domain.Interfaces.Repositories.PersonalData;
using Domain.Interfaces.Repositories.ServicesData;
using Domain.Interfaces.Repositories.Suppliers;
using System.Xml;

namespace Aplication.UsesCases.ServicesManagement;

public class LimitedUpdateServiceUseCase
{
    private readonly IPersonRepository _personRepository;
    private readonly ITourServiceRepository _serviceRepo;
    private readonly IDbContextUnitOfWork _dbContextUnitOfWork;

    public LimitedUpdateServiceUseCase(
        IPersonRepository personRepository,
        ITourServiceRepository serviceRepo,
        IDbContextUnitOfWork dbContextUnitOfWork)
    {
        _personRepository = personRepository;
        _serviceRepo = serviceRepo;
        _dbContextUnitOfWork = dbContextUnitOfWork;
    }

    public async Task<ActionResponse<LimitedTourServicePutDto>> ExecuteAsync(LimitedTourServicePutDto dto, string? personId)
    {
        var personIdValidation = await personId.idManagerOfTourServiceValidator(dto.ServiceId, _serviceRepo);

        if (!personIdValidation.WasSuccessful)
            return personIdValidation.ChangeNullActionResponseType<Guid, LimitedTourServicePutDto>("La persona no se encuentra registrada como Encargado del servicio.");

        //var serviceIdValidatedResult = await dto.ServiceId.GetIdValidatedEntity(_serviceRepo, s => s.Id == dto.ServiceId && s.Supplier.Contacts.Any(c => c.PersonId.ToString() == personId && c.Position == BusinessConstants.ContactPosition.Manager));

        var serviceIdValidatedResult = await dto.ServiceId.GetIdValidatedEntity(_serviceRepo);

        if (!serviceIdValidatedResult.WasSuccessful)
            return serviceIdValidatedResult.ChangeNullActionResponseType<TourService, LimitedTourServicePutDto>("No se encontro un servicio en el que el usuario este registrado como Encargado.");

        var oldService = serviceIdValidatedResult.Result!;

        oldService.Description = dto.Description ?? oldService.Description;
        oldService.Location = dto.Location ?? oldService.Location;

        await _dbContextUnitOfWork.BeginTransactionAsync();


        try
        {
            var updateServiceResult = await _serviceRepo.UpdateAsync(oldService);

            if (!updateServiceResult.WasSuccessful)
            {
                await _dbContextUnitOfWork.RollbackAsync();
                return updateServiceResult.ChangeNullActionResponseType<TourService, LimitedTourServicePutDto>();
            }

            await _dbContextUnitOfWork.CommitAsync();
            return new ActionResponse<LimitedTourServicePutDto>
            {
                Result = dto
            };
        }
        catch (Exception ex)
        {
            await _dbContextUnitOfWork.RollbackAsync();
            return new ActionResponse<LimitedTourServicePutDto>
            {
                WasSuccessful = false,
                Message = "Error inesperado al actualizar el registro: " + ex.Message,
                ResultCode = ResultCode.DatabaseError
            };
        }
    }
}