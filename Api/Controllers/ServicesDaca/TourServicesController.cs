using Api.Controllers.Generics;
using Domain.Entities.ServicesData;
using Domain.Interfaces.Repositories.ServicesData;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.Services;

[ApiController]
[Route("Api/[controller]")]
public class TourServicesController : BasicController<TourService>
{
    public TourServicesController(ITourServiceRepository repository) : base(repository)
    {
    }
}
