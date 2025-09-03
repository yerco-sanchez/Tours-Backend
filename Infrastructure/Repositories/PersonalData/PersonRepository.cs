using Domain.Entities.PersonalData;
using Domain.Interfaces.Repositories.Generics;
using Domain.Interfaces.Repositories.PersonalData;
using Infrastructure.Repositories.Generics;

namespace Infrastructure.Repositories.PersonalData;

public class PersonRepository : BasicRepository<Person>, IPersonRepository
{
    public PersonRepository(IGenericRepository<Person> repository)  : base (repository)
    {
        
    }
}
