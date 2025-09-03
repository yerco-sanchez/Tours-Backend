using Api.Controllers.Generics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.Services;

[ApiController]
[Route("Api/[controller]")]
public class TourServiceTypesController : BasicController<Domain.Entities.ServicesData.TourServiceType>
{
    public TourServiceTypesController(Domain.Interfaces.Repositories.ServicesData.ITourServiceTypeRepository repository) : base(repository)
    {
    }
}
