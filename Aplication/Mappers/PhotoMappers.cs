using Aplication.DTOs.ServicesManagment;
using Aplication.ServicesInterfaces;
using Domain.Entities.ServicesData;
using Domain.Interfaces.Repositories.ServicesData;

namespace Aplication.Mappers;

public static class PhotoMappers
{
    public static PhotoBasicDataDto ToBasicDataDto(this Photo photo, IFileStorageService storageService)
    {
        return new PhotoBasicDataDto
        {
            Description = photo.Description,
            Url = storageService.BuildFileUrl(photo.Url),
        };
    }

    public static PhotoGetDto ToGetDto(this Photo photo, IFileStorageService storageService)
    {
        return new PhotoGetDto
        {
            Id = photo.Id,
            Description = photo.Description,
            Url = storageService.BuildFileUrl(photo.Url),
        };
    }
}
