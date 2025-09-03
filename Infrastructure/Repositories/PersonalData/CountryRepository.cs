using Domain.Entities.PersonalData;
using Domain.Interfaces.Repositories.Generics;
using Domain.Interfaces.Repositories.PersonalData;
using Infrastructure.Repositories.Generics;

namespace Infrastructure.Repositories.PersonalData;

public class CountryRepository : BasicRepository<Country>, ICountryRepository
{
    public CountryRepository(IGenericRepository<Country> repository) : base(repository)
    {

    }
}
