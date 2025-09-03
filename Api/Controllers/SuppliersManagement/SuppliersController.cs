using Aplication.UsesCases.Register;
using Aplication.UsesCases.Services;
using Aplication.UsesCases.ServicesManagement;
using Aplication.UsesCases.User_Management;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Api.Controllers.SuppliersManagement;


[ApiController]
[Route("Api/[controller]")]
public class SuppliersController : ControllerBase
{
    private readonly GetSupplierByManagerUseCase _getSuppliersByManagerUseCase;

    public SuppliersController(GetSupplierByManagerUseCase getSuppliersByManagerUseCase)
    {
        _getSuppliersByManagerUseCase = getSuppliersByManagerUseCase;
    }

    [HttpGet("supliers-by-manager")]
    public async Task<IActionResult> GetAll()
    {
        var personId = User.FindFirstValue("PersonId");
        var result = await _getSuppliersByManagerUseCase.ExecuteAsync(personId);

        if (!result.WasSuccessful)
            return BadRequest(result.Message);

        return Ok(result.Result);
    }

}
