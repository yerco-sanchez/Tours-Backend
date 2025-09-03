using Domain.Entities.ActionResponse;
using Domain.Entities.ServicesData;
using Domain.Interfaces.Repositories.ServicesData;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aplication.UsesCases.Services;

public class GetServicesBySupplierUseCase
{
    private readonly ITourServiceRepository _serviceRepo;

    public GetServicesBySupplierUseCase(ITourServiceRepository serviceRepo)
    {
        _serviceRepo = serviceRepo;
    }

    public async Task<ActionResponse<IEnumerable<TourService>>> ExecuteAsync(Guid supplierId)
    {
        var servicesResponse = await _serviceRepo.GetAsync();
        if (!servicesResponse.WasSuccessful)
            return new ActionResponse<IEnumerable<TourService>>
            {
                WasSuccessful = false,
                Message = servicesResponse.Message
            };

        var services = servicesResponse.Result!
            .Where(s => s.SupplierId == supplierId)
            .ToList();

        return new ActionResponse<IEnumerable<TourService>>
        {
            WasSuccessful = true,
            Result = services
        };
    }
}
