using Aplication.DTOs.Services;
using Aplication.DTOs.ServicesManagment;
using Aplication.ServicesInterfaces;
using Domain.Entities.ServicesData;

namespace Aplication.Mappers;

public static class TourServiceMappers
{
    public static TourService ToTourService(this LimitedTourServicePostDto dto){
        return new TourService
        {
            Name = dto.Name,
            Description = dto.Description,
            TourServiceTypeId = dto.TourServiceTypeId,
            SupplierId = dto.SupplierId,
            Location = dto.Location
        };
    }

    public static TourServiceAllDataDto ToAllDataDto(this TourService tourService, IFileStorageService storageService)
    {
        return new TourServiceAllDataDto
        {
            Id = tourService.Id,
            Name = tourService.Name,
            Description = tourService.Description,
            Location = tourService.Location,
            Photos = tourService.Photos.Select(p => p.ToBasicDataDto(storageService)).ToList(),
            Reviews = tourService.Reviews.Select(p => p.ToReviewBasicDataDto()).ToList(),
            Supplier = tourService.Supplier.Name,
            TourServiceType = tourService.TourServiceType.Name,
            Contacts = tourService.Supplier.Contacts.Select(s => s.ToServiceContactDto()).ToList(),
            
        };
    }


    public static TourServiceCreatedDto ToCreatedDto(this TourService tourService, IFileStorageService storageService)
    {
        return new TourServiceCreatedDto
        {
            Id = tourService.Id,
            Name = tourService.Name,
            Description = tourService.Description,
            Location = tourService.Location,
            Photos = tourService.Photos.Select(p => p.ToBasicDataDto(storageService)).ToList(),
            Supplier = tourService.Supplier.Name,
            TourServiceType = tourService.TourServiceType.Name,
        };
    }


    public static CreateTourServiceDto ToCreateDto(this LimitedTourServicePostDto dto, Guid personId)
    {
        return new CreateTourServiceDto
        {
            PersonId = personId,
            Description = dto.Description,
            Location = dto.Location,
            Name = dto.Name,
            Photos = dto.Photos,
            SupplierId= dto.SupplierId,
            TourServiceTypeId = dto.TourServiceTypeId
        };
    }
}
