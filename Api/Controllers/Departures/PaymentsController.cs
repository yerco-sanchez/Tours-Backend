using Api.Controllers.Generics;
using Domain.Entities.DeparturesData;
using Domain.Interfaces.Repositories.Departures;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.Departures;

[ApiController]
[Route("Api/[controller]")]
public class PaymentsController : BasicController<Payment>
{
    public PaymentsController(IPaymentRepository repository) : base(repository)
    {
    }
}
