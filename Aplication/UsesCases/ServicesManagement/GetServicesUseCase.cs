using Aplication.DTOs.ServicesManagment;
using Aplication.Mappers;
using Aplication.ServicesInterfaces;
using Domain.Entities.ActionResponse;
using Domain.Entities.ServicesData;
using Domain.Interfaces.Repositories.ServicesData;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aplication.UsesCases.ServicesManagement;

public class GetServicesUseCase
{
    private readonly ITourServiceRepository _serviceRepo;
    private readonly IFileStorageService _fileStorage;

    public GetServicesUseCase(ITourServiceRepository serviceRepo, IFileStorageService fileStorage)
    {
        _serviceRepo = serviceRepo;
        _fileStorage = fileStorage;
    }

    public async Task<ActionResponse<IEnumerable<TourServiceAllDataDto>>> ExecuteAsync()
    {
        var servicesResponse = await _serviceRepo.GetAsync();
        if (!servicesResponse.WasSuccessful)
            return new ActionResponse<IEnumerable<TourServiceAllDataDto>>
            {
                WasSuccessful = false,
                Message = servicesResponse.Message
            };

        var services = servicesResponse.Result!;

        return new ActionResponse<IEnumerable<TourServiceAllDataDto>>
        {
            WasSuccessful = true,
            Result = services.Select(s => s.ToAllDataDto(_fileStorage))
        };
    }
}
