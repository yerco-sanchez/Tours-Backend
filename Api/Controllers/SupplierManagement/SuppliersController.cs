using Aplication.DTOs.SupplierManagement;
using Aplication.UsesCases.SupplierManagement;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Api.Controllers.SupplierManagement;

[ApiController]
[Route("Api/[controller]")]
public class SuppliersController : ControllerBase
{
    private readonly CreateSupplierUseCase _createSupplierUseCase;
    private readonly GetSuppliersUseCase _getSuppliersUseCase;
    private readonly GetSupplierByIdUseCase _getSupplierByIdUseCase;
    private readonly UpdateSupplierUseCase _updateSupplierUseCase;
    private readonly DeleteSupplierUseCase _deleteSupplierUseCase;
    private readonly CreateSupplierContactUseCase _createSupplierContactUseCase;
    private readonly UpdateSupplierContactUseCase _updateSupplierContactUseCase;
    private readonly DeleteSupplierContactUseCase _deleteSupplierContactUseCase;

    public SuppliersController(
        CreateSupplierUseCase createSupplierUseCase,
        GetSuppliersUseCase getSuppliersUseCase,
        GetSupplierByIdUseCase getSupplierByIdUseCase,
        UpdateSupplierUseCase updateSupplierUseCase,
        DeleteSupplierUseCase deleteSupplierUseCase,
        CreateSupplierContactUseCase createSupplierContactUseCase,
        UpdateSupplierContactUseCase updateSupplierContactUseCase,
        DeleteSupplierContactUseCase deleteSupplierContactUseCase)
    {
        _createSupplierUseCase = createSupplierUseCase;
        _getSuppliersUseCase = getSuppliersUseCase;
        _getSupplierByIdUseCase = getSupplierByIdUseCase;
        _updateSupplierUseCase = updateSupplierUseCase;
        _deleteSupplierUseCase = deleteSupplierUseCase;
        _createSupplierContactUseCase = createSupplierContactUseCase;
        _updateSupplierContactUseCase = updateSupplierContactUseCase;
        _deleteSupplierContactUseCase = deleteSupplierContactUseCase;
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> GetAllSuppliers()
    {
        var result = await _getSuppliersUseCase.ExecuteAsync();
        if (!result.WasSuccessful)
            return BadRequest(result.Message);
        return Ok(result.Result);
    }

    [HttpGet("{supplierId:guid}")]
    [Authorize]
    public async Task<IActionResult> GetSupplierById(Guid supplierId)
    {
        var result = await _getSupplierByIdUseCase.ExecuteAsync(supplierId);
        if (!result.WasSuccessful)
            return BadRequest(result.Message);
        return Ok(result.Result);
    }

    [HttpPost]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> CreateSupplier([FromBody] SupplierPostDto dto)
    {
        var result = await _createSupplierUseCase.ExecuteAsync(dto);
        if (!result.WasSuccessful)
            return BadRequest(result.Message);
        return Ok(result.Result);
    }

    [HttpPut]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> UpdateSupplier([FromBody] SupplierPutDto dto)
    {
        var result = await _updateSupplierUseCase.ExecuteAsync(dto);
        if (!result.WasSuccessful)
            return BadRequest(result.Message);
        return Ok(result.Result);
    }

    [HttpDelete("{supplierId:guid}")]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> DeleteSupplier(Guid supplierId)
    {
        var result = await _deleteSupplierUseCase.ExecuteAsync(supplierId);
        if (!result.WasSuccessful)
            return BadRequest(result.Message);
        return Ok(result.Result);
    }

    [HttpPost("contacts")]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> CreateSupplierContact([FromBody] SupplierContactPostDto dto)
    {
        var result = await _createSupplierContactUseCase.ExecuteAsync(dto);
        if (!result.WasSuccessful)
            return BadRequest(result.Message);
        return Ok(result.Result);
    }

    [HttpPut("contacts")]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> UpdateSupplierContact([FromBody] SupplierContactPutDto dto)
    {
        var result = await _updateSupplierContactUseCase.ExecuteAsync(dto);
        if (!result.WasSuccessful)
            return BadRequest(result.Message);
        return Ok(result.Result);
    }

    [HttpDelete("contacts/{contactId:guid}")]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> DeleteSupplierContact(Guid contactId)
    {
        var result = await _deleteSupplierContactUseCase.ExecuteAsync(contactId);
        if (!result.WasSuccessful)
            return BadRequest(result.Message);
        return Ok(result.Result);
    }
}
