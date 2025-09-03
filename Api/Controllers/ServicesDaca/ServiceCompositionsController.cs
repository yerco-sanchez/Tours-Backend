using Api.Controllers.Generics;
using Domain.Entities.ServicesData;
using Domain.Interfaces.Repositories.ServicesData;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.Services;

[ApiController]
[Route("Api/Basic/[controller]")]
public class ServiceCompositionsController : BasicController<ServiceComposition>
{
    public ServiceCompositionsController(IServiceCompositionRepository repository) : base(repository)
    {
    }
}