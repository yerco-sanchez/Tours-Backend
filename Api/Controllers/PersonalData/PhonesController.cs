using Api.Controllers.Generics;
using Domain.Entities.PersonalData;
using Domain.Interfaces.Repositories.Generics;
using Domain.Interfaces.Repositories.PersonalData;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.PersonalData;

[ApiController]
[Route("Api/[controller]")]
public class PhonesController : BasicController<Phone>
{
    public PhonesController(IPhoneRepository repository) : base(repository)
    {
    }
}
