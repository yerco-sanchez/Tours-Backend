using Domain.Entities.ServicesData;
using Domain.Interfaces.Repositories.Generics;
using Domain.Interfaces.Repositories.ServicesData;
using Infrastructure.Repositories.Generics;


namespace Infrastructure.Repositories.Services;

public class PhotoRepository : BasicRepository<Photo>, IPhotoRepository
{
    public PhotoRepository(IGenericRepository<Photo> repository) : base(repository)
    {
    }
}
