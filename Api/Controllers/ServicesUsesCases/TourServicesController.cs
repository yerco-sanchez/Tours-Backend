using Aplication.DTOs.Services;
using Aplication.UsesCases.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.ServicesUsesCases;

[ApiController]
[Route("api/[controller]")]
public class TourServicesController : ControllerBase
{
    private readonly CreateTourServiceUseCase _createTourServiceUseCase;
    private readonly UpdateTourServiceUseCase _updateTourServiceUseCase;
    private readonly DeleteTourServiceUseCase _deleteTourServiceUseCase;
    private readonly GetServicesBySupplierUseCase _getServicesBySupplierUseCase;
    private readonly CreateServiceCompositionUseCase _createServiceCompositionUseCase;

    public TourServicesController(
        CreateTourServiceUseCase _createTourServiceUseCase,
        UpdateTourServiceUseCase updateTourServiceUseCase,
        DeleteTourServiceUseCase deleteTourServiceUseCase,
        GetServicesBySupplierUseCase getServicesBySupplierUseCase,
        CreateServiceCompositionUseCase createServiceCompositionUseCase)
    {
        _createTourServiceUseCase = _createTourServiceUseCase;
        _updateTourServiceUseCase = updateTourServiceUseCase;
        _deleteTourServiceUseCase = deleteTourServiceUseCase;
        _getServicesBySupplierUseCase = getServicesBySupplierUseCase;
        _createServiceCompositionUseCase = createServiceCompositionUseCase;
    }


    /// Crear un nuevo servicio turístico

    /// Actualizar un servicio existente

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateService(Guid id, [FromBody] UpdateTourServiceDto dto)
    {
        dto.Id = id;
        var result = await _updateTourServiceUseCase.ExecuteAsync(dto);
        if (!result.WasSuccessful)
            return NotFound(result.Message);

        return Ok(result.Result);
    }


    /// Eliminar un servicio turístico

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteService(Guid id)
    {
        var result = await _deleteTourServiceUseCase.ExecuteAsync(id);
        if (!result.WasSuccessful)
            return NotFound(result.Message);

        return Ok(new { Deleted = result.Result });
    }


    /// Obtener todos los servicios de un proveedor

    [HttpGet("supplier/{supplierId:guid}")]
    public async Task<IActionResult> GetServicesBySupplier(Guid supplierId)
    {
        var result = await _getServicesBySupplierUseCase.ExecuteAsync(supplierId);
        if (!result.WasSuccessful)
            return BadRequest(result.Message);

        return Ok(result.Result);
    }


    /// Crear composición de servicio (asociar subservicios)

    [HttpPost("composition")]
    public async Task<IActionResult> CreateComposition([FromBody] CreateServiceCompositionDto dto)
    {
        var result = await _createServiceCompositionUseCase.ExecuteAsync(dto);
        if (!result.WasSuccessful)
            return BadRequest(result.Message);

        return Ok(result.Result);
    }
}
