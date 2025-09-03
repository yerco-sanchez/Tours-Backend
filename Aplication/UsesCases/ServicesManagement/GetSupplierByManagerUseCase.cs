using Aplication.DTOs.ServicesManagment;
using Aplication.Interfaces.UnitsOfWork;
using Aplication.Mappers;
using Aplication.ServicesInterfaces;
using Aplication.Validators;
using Domain.Constants;
using Domain.Entities.ActionResponse;
using Domain.Entities.ServicesData;
using Domain.Entities.SuppliersData;
using Domain.Interfaces.Repositories.PersonalData;
using Domain.Interfaces.Repositories.ServicesData;
using Domain.Interfaces.Repositories.Suppliers;

namespace Aplication.UsesCases.ServicesManagement;

public class GetSupplierByManagerUseCase
{
    private readonly ISupplierRepository _supplierRepository;
    private readonly ITourServiceRepository _serviceRepo;
    private readonly IPhotoRepository _photoRepo;
    private readonly IDbContextUnitOfWork _contextUnitOfWork;
    private readonly IFileStorageService _fileStorageService;
    private readonly IPersonRepository _personRepository;

    public GetSupplierByManagerUseCase(
        ISupplierRepository supplierRepository,
        ITourServiceTypeRepository typeRepository,
        ITourServiceRepository serviceRepo,
        ISupplierContactRepository supplierContactRepository,
        IPhotoRepository photoRepo,
        IDbContextUnitOfWork contextUnitOfWork,
        IFileStorageService fileStorageService,
        IPersonRepository personRepository)
    {
        _supplierRepository = supplierRepository;
        _serviceRepo = serviceRepo;
        _photoRepo = photoRepo;
        _contextUnitOfWork = contextUnitOfWork;
        _fileStorageService = fileStorageService;
        _personRepository = personRepository;
    }

    public async Task<ActionResponse<IEnumerable<SupplierGetDto>>> ExecuteAsync(string? personId)
    {

        var personIdValidation = await personId.IdValidator(_personRepository);

        if (!personIdValidation.WasSuccessful)
            return personIdValidation.ChangeNullActionResponseType<Guid, IEnumerable<SupplierGetDto>>("Identificador de la persona no válido.");

        var suppliers = await _supplierRepository.GetAsync(false);

        if (!suppliers.WasSuccessful)
            return suppliers.ChangeNullActionResponseType<IEnumerable<Supplier>, IEnumerable<SupplierGetDto>>("Error al cargar los servicios.");

        var suppliersByManager = suppliers.Result!.Where(s => s.Contacts.Any(c => c.PersonId.ToString() == personId && c.Position == BusinessConstants.ContactPosition.Manager));

        return new ActionResponse<IEnumerable<SupplierGetDto>>
        {
            WasSuccessful = true,
            Result = suppliersByManager.Select(s => s.ToGetDto()),
        };
    }
}
