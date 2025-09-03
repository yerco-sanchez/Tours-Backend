using Aplication.DTOs.Services;
using Domain.Entities.ActionResponse;
using Domain.Entities.ServicesData;
using Domain.Interfaces.Repositories.ServicesData;
using Aplication.Interfaces.UnitsOfWork;
using Aplication.Services;
using Microsoft.AspNetCore.Http;
using Aplication.ServicesInterfaces;
using Aplication.Mappers;   
using Domain.Interfaces.Repositories.Suppliers;
using Domain.Constants;
using Aplication.DTOs.ServicesManagment;
using Aplication.Validators;

public class CreateTourServiceUseCase
{
    private readonly ISupplierRepository _supplierRepository;
    private readonly ITourServiceTypeRepository _typeRepository;
    private readonly ITourServiceRepository _serviceRepo;
    private readonly ISupplierContactRepository _supplierContactRepository;
    private readonly IPhotoRepository _photoRepo;
    private readonly IDbContextUnitOfWork _contextUnitOfWork;
    private readonly IFileStorageService _fileStorageService;

    public CreateTourServiceUseCase(
        ISupplierRepository supplierRepository,
        ITourServiceTypeRepository typeRepository,
        ITourServiceRepository serviceRepo,
        ISupplierContactRepository supplierContactRepository,
        IPhotoRepository photoRepo,
        IDbContextUnitOfWork contextUnitOfWork,
        IFileStorageService fileStorageService)
    {
        _supplierRepository = supplierRepository;
        _typeRepository = typeRepository;
        _serviceRepo = serviceRepo;
        _supplierContactRepository = supplierContactRepository;
        _photoRepo = photoRepo;
        _contextUnitOfWork = contextUnitOfWork;
        _fileStorageService = fileStorageService;
    }

    public async Task<ActionResponse<TourServiceCreatedDto>> ExecuteAsync(LimitedTourServicePostDto dto, string? personId)
    { 
        var existingSupplier = await _supplierRepository.GetAsync(s => s.Id == dto.SupplierId);

        if (!existingSupplier.WasSuccessful)
        {
            return new ActionResponse<TourServiceCreatedDto>
            {
                WasSuccessful = false,
                Message = "El proveedor no existe",
                ResultCode = ResultCode.DatabaseError
            };
        }

        if (string.IsNullOrEmpty(personId))
        {
            return new ActionResponse<TourServiceCreatedDto>
            {
                WasSuccessful = false,
                Message = "El identificador de la persona no puede ser nulo.",
                ResultCode = ResultCode.InputError
            };
        }


        var asignedSuplierCotact = await _supplierContactRepository
            .GetAsync(s => s.SupplierId == dto.SupplierId && s.PersonId.ToString() == personId && s.Position == BusinessConstants.ContactPosition.Manager);

        if (!asignedSuplierCotact.WasSuccessful)
        {
            return new ActionResponse<TourServiceCreatedDto>
            {
                WasSuccessful = false,
                Message = $"El usuario no esta registrado como {BusinessConstants.ContactPosition.Manager} del proveedor.",
                ResultCode = ResultCode.DatabaseError
            };
        }


        var existing = await _serviceRepo.GetAsync(s => s.Name == dto.Name);
        if (existing.WasSuccessful && existing.Result != null)
        {
            return new ActionResponse<TourServiceCreatedDto>
            {
                WasSuccessful = false,
                Message = "El servicio ya existe",
                ResultCode = ResultCode.DatabaseError
            };
        }

        var existingType = await _typeRepository.GetAsync(s => s.Id == dto.TourServiceTypeId);

        if (!existingType.WasSuccessful)
        {
            return new ActionResponse<TourServiceCreatedDto>
            {
                WasSuccessful = false,
                Message = "El tipo de servicio no existe",
                ResultCode = ResultCode.DatabaseError
            };
        }

        await _contextUnitOfWork.BeginTransactionAsync();

        try
        {
            var service = dto.ToTourService();

            var createServiceResult = await _serviceRepo.AddAsync(service);
            if (!createServiceResult.WasSuccessful)
            {
                await _contextUnitOfWork.RollbackAsync();
                return new ActionResponse<TourServiceCreatedDto>
                {
                    WasSuccessful = false,
                    Message = createServiceResult.Message,
                    ResultCode = createServiceResult.ResultCode
                };
            }

            if (dto.Photos != null && dto.Photos.Any())
            {
                foreach (CreatePhotoDto photoDto in dto.Photos)
                {
                    var photoFile = photoDto.Photo;
                    if (photoFile.Length == 0)
                        continue;

                    var storageResult = await _fileStorageService.SaveFileAsync(photoFile);
                    if (!storageResult.WasSuccessful)
                    {
                        await _contextUnitOfWork.RollbackAsync();
                        return new ActionResponse<TourServiceCreatedDto>
                        {
                            WasSuccessful = false,
                            Message = "Error al guardar la foto: " + storageResult.Message,
                            ResultCode = ResultCode.DatabaseError
                        };
                    }

                    var photo = new Photo
                    {
                        TourServiceId = createServiceResult.Result!.Id,
                        Url = storageResult.Result!,
                        Description = photoDto.Description
                    };
                    var photoResult = await _photoRepo.AddAsync(photo);
                    if (!photoResult.WasSuccessful)
                    {
                        await _contextUnitOfWork.RollbackAsync();
                        return new ActionResponse<TourServiceCreatedDto>
                        {
                            WasSuccessful = false,
                            Message = photoResult.Message,
                            ResultCode = photoResult.ResultCode
                        };
                    }
                }
            }

            await _contextUnitOfWork.CommitAsync();
            return new ActionResponse<TourServiceCreatedDto>
            {
                WasSuccessful = true,
                Message = "Servicio y fotos creados correctamente",
                Result = createServiceResult.Result!.ToCreatedDto(_fileStorageService),
                ResultCode = ResultCode.Ok
            };
        }
        catch (Exception ex)
        {
            await _contextUnitOfWork.RollbackAsync();
            return new ActionResponse<TourServiceCreatedDto>
            {
                WasSuccessful = false,
                Message = "Error inesperado: " + ex.Message,
                ResultCode = ResultCode.DatabaseError
            };
        }
    }
}