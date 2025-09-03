using Domain.Entities.PersonalData;
using Domain.Interfaces.Repositories.Generics;
using Domain.Interfaces.Repositories.PersonalData;
using Infrastructure.Repositories.Generics;

namespace Infrastructure.Repositories.PersonalData;

public class EmailRepository : BasicRepository<Email>, IEmailRepository
{
    public EmailRepository(IGenericRepository<Email> repository) : base(repository)
    {
    }
}
