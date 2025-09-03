using Api.Controllers.Generics;
using Domain.Entities.SuppliersData;
using Domain.Interfaces.Repositories.Suppliers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.Suppliers;

[ApiController]
[Route("Api/[controller]")]
public class SupplierTypesController : BasicController<SupplierType>
{
    public SupplierTypesController(ISupplierTypeRepository repository) : base(repository)
    {
    }
}
