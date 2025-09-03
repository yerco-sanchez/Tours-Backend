using Domain.Entities.ServicesData;
using Domain.Interfaces.Repositories.Generics;
using Domain.Interfaces.Repositories.ServicesData;
using Infrastructure.Repositories.Generics;


namespace Infrastructure.Repositories.Services;

public class ServiceCompositionRepository : BasicRepository<ServiceComposition>, IServiceCompositionRepository
{
    public ServiceCompositionRepository(IGenericRepository<ServiceComposition> repository) : base(repository)
    {
    }
}