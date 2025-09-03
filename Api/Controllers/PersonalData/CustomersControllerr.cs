using Api.Controllers.Generics;
using Domain.Entities.PersonalData;
using Domain.Interfaces.Repositories.PersonalData;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.PersonalData;

[ApiController]
[Route("Api/[controller]")]
public class CustomersController : BasicController<Customer>
{
    public CustomersController(ICustomerRepository repository) : base(repository)
    {
    }
}
