using Domain.Entities.ServicesData;
using Domain.Interfaces.Repositories.Generics;
using Domain.Interfaces.Repositories.ServicesData;
using Infrastructure.Repositories.Generics;


namespace Infrastructure.Repositories.Services;

public class TourServiceTypeRepository : BasicRepository<TourServiceType>, ITourServiceTypeRepository
{
    public TourServiceTypeRepository(IGenericRepository<TourServiceType> repository) : base(repository)
    {
    }
}
