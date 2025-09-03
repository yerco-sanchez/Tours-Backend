using Aplication.DTOs.ServicesManagment;
using Aplication.Interfaces.UnitsOfWork;
using Aplication.Mappers;
using Aplication.Validators;
using Domain.Constants;
using Domain.Entities.ActionResponse;
using Domain.Interfaces.Repositories.PersonalData;
using Domain.Interfaces.Repositories.ServicesData;

namespace Aplication.UsesCases.ServicesManagement;

public class DeletePhotoUseCase
{

    private readonly IPhotoRepository _photoRepo;
    private readonly IPersonRepository _personRepository;
    private readonly ITourServiceRepository _tourServiceRepository;
    private readonly IDbContextUnitOfWork _dbContextUnitOfWork;

    public DeletePhotoUseCase(IPhotoRepository photoRepo, IPersonRepository personRepository, ITourServiceRepository tourServiceRepository, IDbContextUnitOfWork dbContextUnitOfWork)
    {
        _photoRepo = photoRepo;
        _personRepository = personRepository;
        _tourServiceRepository = tourServiceRepository;
        _dbContextUnitOfWork = dbContextUnitOfWork;
    }

    public async Task<ActionResponse<bool>> ExecuteAsync(Guid photoId, Guid serviceId, string? personId)
    {
        var idPersonValidationResult = await personId.IdValidator(_personRepository);

        if (!idPersonValidationResult.WasSuccessful)
            return idPersonValidationResult.ChangeNullActionResponseType<Guid, bool>("Identificador de la persona no válido.");

        var idServiceValidationResult = await serviceId.IdValidator(_tourServiceRepository, s => s.Id == serviceId && s.Supplier.Contacts.Any(c => c.PersonId.ToString() == personId && c.Position == BusinessConstants.ContactPosition.Manager));

        if (!idServiceValidationResult.WasSuccessful)
            return idServiceValidationResult.ChangeNullActionResponseType<Guid, bool>("No se encontro un servicio en el que el usuario este registrado como Encargado.");

        await _dbContextUnitOfWork.BeginTransactionAsync();

        try
        {
            var deleteResponse = await _photoRepo.DeleteAsync(photoId);

            if (!deleteResponse.WasSuccessful)
            {
                await _dbContextUnitOfWork.RollbackAsync();
                return new ActionResponse<bool>
                {
                    WasSuccessful = false,
                    Message = deleteResponse.Message,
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
                Message = "Error inesperado al eliminar la fotografía " + ex.Message,
                ResultCode = ResultCode.DatabaseError,
            };
        }
    }

}
