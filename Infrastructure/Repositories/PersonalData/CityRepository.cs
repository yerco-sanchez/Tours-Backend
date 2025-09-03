using Domain.Entities.PersonalData;
using Domain.Interfaces.Repositories.Generics;
using Domain.Interfaces.Repositories.PersonalData;
using Infrastructure.Repositories.Generics;

namespace Infrastructure.Repositories.PersonalData;

public class CityRepository : BasicRepository<City>, ICityRepository
{
    public CityRepository(IGenericRepository<City> repository) : base(repository)
    {
    }
}
