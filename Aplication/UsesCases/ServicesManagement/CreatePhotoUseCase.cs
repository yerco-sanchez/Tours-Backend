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

public class CreatePhotoUseCase
{
    private readonly ITourServiceRepository _serviceRepo;
    private readonly IPhotoRepository _photoRepo;
    private readonly IDbContextUnitOfWork _contextUnitOfWork;
    private readonly IFileStorageService _fileStorageService;
    private readonly IPersonRepository _personRepository;

    public CreatePhotoUseCase(
        ITourServiceRepository serviceRepo,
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

    public async Task<ActionResponse<CreatePhotoDto>> ExecuteAsync(CreatePhotoDto dto, Guid serviceId, string? personId)
    {
        var personIdValidation = await personId.IdValidator(_personRepository);

        if (!personIdValidation.WasSuccessful)
            return personIdValidation.ChangeNullActionResponseType<Guid, CreatePhotoDto>("Identificador de la persona no válido.");

        var serviceIdValidatedResult = await serviceId.GetIdValidatedEntity(_serviceRepo, s => s.Id == serviceId && s.Supplier.Contacts.Any(c => c.PersonId.ToString() == personId && c.Position == BusinessConstants.ContactPosition.Manager));

        if (!serviceIdValidatedResult.WasSuccessful)
            return serviceIdValidatedResult.ChangeNullActionResponseType<TourService, CreatePhotoDto>("No se encontro un servicio en el que el usuario este registrado como Encargado.");


        await _contextUnitOfWork.BeginTransactionAsync();

        try
        {
            var photoFile = dto.Photo;

            var storageResult = await _fileStorageService.SaveFileAsync(photoFile);
            if (!storageResult.WasSuccessful)
            {
                await _contextUnitOfWork.RollbackAsync();
                return new ActionResponse<CreatePhotoDto>
                {
                    WasSuccessful = false,
                    Message = "Error al guardar la foto: " + storageResult.Message,
                    ResultCode = ResultCode.DatabaseError
                };
            }

            var photo = new Photo
            {
                TourServiceId = serviceId,
                Url = storageResult.Result!,
                Description = dto.Description
            };

            var photoResult = await _photoRepo.AddAsync(photo);
            if (!photoResult.WasSuccessful)
            {
                await _contextUnitOfWork.RollbackAsync();
                return photoResult.ChangeNullActionResponseType<Photo, CreatePhotoDto>();
            }

            await _contextUnitOfWork.CommitAsync();

            return new ActionResponse<CreatePhotoDto>
            {
                Result = dto,
            };
        }
        catch (Exception ex)
        {
            await _contextUnitOfWork.RollbackAsync();
            return new ActionResponse<CreatePhotoDto>
            {
                WasSuccessful = false,
                Message = "Error inesperado al registrar la foto: " + ex.Message,
                ResultCode = ResultCode.DatabaseError
            };
        }
    }
}

