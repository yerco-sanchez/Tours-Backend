using Domain.Entities.PersonalData;
using Domain.Interfaces.Repositories.Generics;
using Domain.Interfaces.Repositories.PersonalData;
using Infrastructure.Repositories.Generics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories.PersonalData;

public class AddressRepository : BasicRepository<Address>, IAddressRepository
{
    public AddressRepository(IGenericRepository<Address> repository) : base(repository)
    {
        
    }
}
