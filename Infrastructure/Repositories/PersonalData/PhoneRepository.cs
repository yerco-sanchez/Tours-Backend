using Domain.Entities.PersonalData;
using Domain.Interfaces.Repositories.Generics;
using Domain.Interfaces.Repositories.PersonalData;
using Infraestruture.Data;
using Infrastructure.Repositories.Generics;

namespace Infrastructure.Repositories.PersonalData;

public class PhoneRepository : BasicRepository<Phone>, IPhoneRepository
{
    public PhoneRepository(IGenericRepository<Phone> repository) : base (repository)
    {
    }
}
