using Api.Controllers.Generics;
using Domain.Entities.SuppliersData;
using Domain.Interfaces.Repositories.Suppliers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.Suppliers;

[ApiController]
[Route("Api/[controller]")]
public class SupplierContactsController : BasicController<SupplierContact>
{
    public SupplierContactsController(ISupplierContactRepository repository) : base(repository)
    {
    }
}
