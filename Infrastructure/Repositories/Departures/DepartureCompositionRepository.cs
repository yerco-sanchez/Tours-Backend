using Domain.Entities.DeparturesData;
using Domain.Interfaces.Repositories.Departures;
using Domain.Interfaces.Repositories.Generics;
using Infrastructure.Repositories.Generics;

namespace Infrastructure.Repositories.Departures;

public class DepartureCompositionRepository : BasicRepository<DepartureComposition>, IDepartureCompositionRepository
{
    public DepartureCompositionRepository(IGenericRepository<DepartureComposition> repository) : base(repository)
    {
    }
}
