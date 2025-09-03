using Api.Controllers.Generics;
using Domain.Entities.DeparturesData;
using Domain.Interfaces.Repositories.Departures;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.Departures;

[ApiController]
[Route("Api/Basic/[controller]")]
public class ReservationsController : BasicController<Reservation>
{
    public ReservationsController(IReservationRepository repository) : base(repository)
    {
    }
}
