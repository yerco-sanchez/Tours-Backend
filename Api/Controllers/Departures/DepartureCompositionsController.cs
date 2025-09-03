using Api.Controllers.Generics;
using Domain.Entities.DeparturesData;
using Domain.Interfaces.Repositories.Departures;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.Departures;

[ApiController]
[Route("Api/[controller]")]
public class DepartureCompositionsController : BasicController<DepartureComposition>
{
    public DepartureCompositionsController(IDepartureCompositionRepository repository) : base(repository)
    {
    }
}
