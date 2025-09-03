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

namespace Aplication.UsesCases.ServicesManagement;

public class UpdatePhotoUseCase
{
    private readonly ITourServiceRepository _serviceRepo;
    private readonly IPhotoRepository _photoRepo;
    private readonly IDbContextUnitOfWork _contextUnitOfWork;
    private readonly IFileStorageService _fileStorageService;
    private readonly IPersonRepository _personRepository;

    public UpdatePhotoUseCase(
        ISupplierRepository supplierRepository,
        ITourServiceTypeRepository typeRepository,
        ITourServiceRepository serviceRepo,
        ISupplierContactRepository supplierContactRepository,
        IPhotoRepository photoRepo,
        IDbContextUnitOfWork contextUnitOfWork,
        IFileStorageService fileStorageService,
        IPersonRepository personRepository)
    {
        _serviceRepo = serviceRepo;
        _photoRepo = photoRepo;
        _contextUnitOfWork = contextUnitOfWork;
        _fileStorageService = fileStorageService;
        _personRepository = personRepository;
    }

    public async Task<ActionResponse<PhotoPutDto>> ExecuteAsync(PhotoPutDto dto, Guid serviceId, string? personId)
    {
        var personIdValidation = await personId.IdValidator(_personRepository);

        if (!personIdValidation.WasSuccessful)
            return personIdValidation.ChangeNullActionResponseType<Guid, PhotoPutDto>("Identificador de la persona no válido.");

        var serviceIdValidatedResult = await serviceId.GetIdValidatedEntity(_serviceRepo, s => s.Id == serviceId && s.Supplier.Contacts.Any(c => c.PersonId.ToString() == personId && c.Position == BusinessConstants.ContactPosition.Manager));

        if (!serviceIdValidatedResult.WasSuccessful)
            return serviceIdValidatedResult.ChangeNullActionResponseType<TourService, PhotoPutDto>("No se encontro un servicio en el que el usuario este registrado como Encargado.");

        var photoIdValidatedEntity = await dto.Id.GetIdValidatedEntity(_photoRepo);

        if (!personIdValidation.WasSuccessful)
            return personIdValidation.ChangeNullActionResponseType<Guid, PhotoPutDto>("Identificador de la fotografía no válido.");

        await _contextUnitOfWork.BeginTransactionAsync();

        try
        {
            var photoFile = photoIdValidatedEntity.Result!;

            photoFile.Description = dto.NewDescription;

            var updateResult = await _photoRepo.UpdateAsync(photoFile);

            if (!updateResult.WasSuccessful)
            {
                await _contextUnitOfWork.RollbackAsync();
                return new ActionResponse<PhotoPutDto>
                {
                    WasSuccessful = false,
                    Message = "Error al actualizar la foto: " + updateResult.Message,
                    ResultCode = ResultCode.DatabaseError
                };
            }

            await _contextUnitOfWork.CommitAsync();

            return new ActionResponse<PhotoPutDto>
            {
                Result = dto,
            };
        }
        catch (Exception ex)
        {
            await _contextUnitOfWork.RollbackAsync();
            return new ActionResponse<PhotoPutDto>
            {
                WasSuccessful = false,
                Message = "Error inesperado al actualizar el registro" + ex.Message,
                ResultCode = ResultCode.DatabaseError
            };
        }
    }
}
