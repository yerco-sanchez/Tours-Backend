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

public class GetPhotosOfServiceUseCase
{
    private readonly ITourServiceRepository _serviceRepo;
    private readonly IPhotoRepository _photoRepo;
    private readonly IDbContextUnitOfWork _contextUnitOfWork;
    private readonly IFileStorageService _fileStorageService;
    private readonly IPersonRepository _personRepository;

    public GetPhotosOfServiceUseCase(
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

    public async Task<ActionResponse<ICollection<PhotoGetDto>>> ExecuteAsync(Guid serviceId, string? personId)
    {
        var personIdValidation = await personId.IdValidator(_personRepository);

        if (!personIdValidation.WasSuccessful)
            return personIdValidation.ChangeNullActionResponseType<Guid, ICollection<PhotoGetDto>>("Identificador de la persona no válido.");

        var serviceIdValidatedResult = await serviceId.GetIdValidatedEntity(_serviceRepo, s => s.Id == serviceId && s.Supplier.Contacts.Any(c => c.PersonId.ToString() == personId && c.Position == BusinessConstants.ContactPosition.Manager));

        if (!serviceIdValidatedResult.WasSuccessful)
            return serviceIdValidatedResult.ChangeNullActionResponseType<TourService, ICollection<PhotoGetDto>>("No se encontro un servicio en el que el usuario este registrado como Encargado.");

        try
        {
            var photosResult = await _photoRepo.GetAsync();

            if (!photosResult.WasSuccessful)
            {
                await _contextUnitOfWork.RollbackAsync();
                return new ActionResponse<ICollection<PhotoGetDto>>
                {
                    WasSuccessful = false,
                    Message = "Error al recuperar los datos de las fotografías: " + photosResult.Message,
                    ResultCode = ResultCode.DatabaseError
                };
            }


            return new ActionResponse<ICollection<PhotoGetDto>>
            {
                Result = photosResult.Result!.Where(s => s.TourServiceId == serviceId).Select(s => s.ToGetDto(_fileStorageService)).ToList()
            };
        }
        catch (Exception ex)
        {
            return new ActionResponse<ICollection<PhotoGetDto>>
            {
                WasSuccessful = false,
                Message = "Error inesperado al registrar la foto: " + ex.Message,
                ResultCode = ResultCode.DatabaseError
            };
        }
    }
}

