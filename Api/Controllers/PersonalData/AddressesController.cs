using Api.Controllers.Generics;
using Domain.Entities.PersonalData;
using Domain.Interfaces.Repositories.PersonalData;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.PersonalData;

[ApiController]
[Route("Api/[controller]")]
public class AddressesController : BasicController<Address>
{
    public AddressesController(IAddressRepository repository) : base(repository)
    {
        
    }
}
