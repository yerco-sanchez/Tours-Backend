using Aplication.DTOs.ServicesManagment;
using Aplication.DTOs.User_Management;
using Aplication.Interfaces.UnitsOfWork;
using Aplication.Mappers;
using Aplication.ServicesInterfaces;
using Aplication.Validators;
using Domain.Constants;
using Domain.Entities.ActionResponse;
using Domain.Entities.PersonalData;
using Domain.Interfaces.Repositories.PersonalData;
using Domain.Interfaces.Repositories.ServicesData;

namespace Aplication.UsesCases.ServicesManagement;

public class DeleteServiceUseCase
{

    private readonly ITourServiceRepository _serviceRepo;
    private readonly IPersonRepository _personRepository;
    private readonly IDbContextUnitOfWork _dbContextUnitOfWork;

    public DeleteServiceUseCase(ITourServiceRepository serviceRepo, IPersonRepository personRepository, IDbContextUnitOfWork dbContextUnitOfWork)
    {
        _serviceRepo = serviceRepo;
        _personRepository = personRepository;
        _dbContextUnitOfWork = dbContextUnitOfWork;
    }

    public async Task<ActionResponse<bool>> ExecuteAsync(DeleteServiceDto dto)
    {
        var idPersonValidationResult = await dto.PersonId.IdValidator(_personRepository);

        if (!idPersonValidationResult.WasSuccessful)
            return idPersonValidationResult.ChangeNullActionResponseType<Guid, bool>("Identificador de la persona no válido.");

        var idServiceValidationResult = await dto.ServiceId.IdValidator(_serviceRepo, s => s.Id == dto.ServiceId && s.Supplier.Contacts.Any(c => c.PersonId.ToString() == dto.PersonId && c.Position == BusinessConstants.ContactPosition.Manager));

        if (!idServiceValidationResult.WasSuccessful)
            return idServiceValidationResult.ChangeNullActionResponseType<Guid, bool>("No se encontro un servicio en el que el usuario este registrado como Encargado.");

        await _dbContextUnitOfWork.BeginTransactionAsync();

        try
        {
            var servicesResponse = await _serviceRepo.DeleteAsync(idServiceValidationResult.Result);

            if (!servicesResponse.WasSuccessful)
            {
                await _dbContextUnitOfWork.RollbackAsync();
                return new ActionResponse<bool>
                {
                    WasSuccessful = false,
                    Message = servicesResponse.Message,
                    ResultCode = ResultCode.DatabaseError
                };
            }

            await _dbContextUnitOfWork.CommitAsync();
            return new ActionResponse<bool>
            {
                Result = true,
            };
        }
        catch (Exception ex)
        {
            return new ActionResponse<bool>
            {
                WasSuccessful = false,
                Message = "Error inesperado al eliminar el servicio " + ex.Message,
                ResultCode = ResultCode.DatabaseError,
            };
        }
    }
}