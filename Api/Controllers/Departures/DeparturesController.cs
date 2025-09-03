using Aplication.DTOs.DepartureManagement;
using Aplication.UsesCases.DepartureManagement;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Api.Controllers.Departures;

[ApiController]
[Route("Api/[controller]")]
public class DeparturesController : ControllerBase
{
    private readonly GetDeparturesOfServiceUseCase _getDeparturesOfServiceUseCase;
    private readonly CreateDepartureUseCase _createDepartureUseCase;
    private readonly UpdateDepartureUseCase _updateDepartureUseCase;
    private readonly DeleteDepartureUseCase _deleteDepartureUseCase;

    public DeparturesController(
        GetDeparturesOfServiceUseCase getDeparturesOfServiceUseCase,
        CreateDepartureUseCase createDepartureUseCase,
        UpdateDepartureUseCase updateDepartureUseCase,
        DeleteDepartureUseCase deleteDepartureUseCase)
    {
        _getDeparturesOfServiceUseCase = getDeparturesOfServiceUseCase;
        _createDepartureUseCase = createDepartureUseCase;
        _updateDepartureUseCase = updateDepartureUseCase;
        _deleteDepartureUseCase = deleteDepartureUseCase;
    }

    [HttpGet("service/{serviceId:guid}")]
    [Authorize]
    public async Task<IActionResult> GetDeparturesByService(Guid serviceId)
    {
        var result = await _getDeparturesOfServiceUseCase.ExecuteAsync(serviceId);
        if (!result.WasSuccessful)
            return BadRequest(result.Message);
        return Ok(result.Result);
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> CreateDeparture([FromBody] CreateDepartureDto dto)
    {
        var personId = User.FindFirstValue("PersonId");
        var result = await _createDepartureUseCase.ExecuteAsync(dto, personId);
        if (!result.WasSuccessful)
            return BadRequest(result.Message);
        return Ok(result.Result);
    }

    [HttpPut]
    [Authorize]
    public async Task<IActionResult> UpdateDeparture([FromBody] DeparturePutDto dto)
    {
        var personId = User.FindFirstValue("PersonId");
        var result = await _updateDepartureUseCase.ExecuteAsync(dto, personId);
        if (!result.WasSuccessful)
            return BadRequest(result.Message);
        return Ok(result.Result);
    }

    [HttpDelete("{departureId:guid}")]
    [Authorize]
    public async Task<IActionResult> DeleteDeparture(Guid departureId)
    {
        var personId = User.FindFirstValue("PersonId");
        var result = await _deleteDepartureUseCase.ExecuteAsync(departureId, personId);
        if (!result.WasSuccessful)
            return BadRequest(result.Message);
        return Ok(result.Result);
    }
}
