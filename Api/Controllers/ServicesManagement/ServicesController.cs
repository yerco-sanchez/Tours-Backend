using Aplication.DTOs.Services;
using Aplication.DTOs.ServicesManagment;
using Aplication.UsesCases.ServicesManagement;
using Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Api.Controllers.ServicesManagement;

[ApiController]
[Route("Api/[controller]")]
public class ServicesController : ControllerBase
{
    private readonly CreateTourServiceUseCase _createTourServiceUseCase;
    private readonly GetServicesUseCase _getServicesUseCase;
    private readonly DeleteServiceUseCase _deleteServiceUseCase;
    private readonly LimitedUpdateServiceUseCase _limitedUpdateServiceUseCase;

    public ServicesController(
        CreateTourServiceUseCase createTourServiceUseCase, 
        GetServicesUseCase getServicesUseCase,
        DeleteServiceUseCase deleteServiceUseCase,
        LimitedUpdateServiceUseCase limitedUpdateServiceUseCase)
    {
        _createTourServiceUseCase = createTourServiceUseCase;
        _getServicesUseCase = getServicesUseCase;
        _deleteServiceUseCase = deleteServiceUseCase;
        _limitedUpdateServiceUseCase = limitedUpdateServiceUseCase;
    }

    [HttpPost("register")]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> CreateTourService([FromForm]LimitedTourServicePostDto request)
    {
        var personId = User.FindFirstValue("PersonId");

        var result = await _createTourServiceUseCase.ExecuteAsync(request, personId);

        if (!result.WasSuccessful)
            return BadRequest(result.Message);

        return Ok(result.Result);
    }   

    [HttpGet]
    public async Task<IActionResult> GetAllServices()
    {
        var result = await _getServicesUseCase.ExecuteAsync();

        if (!result.WasSuccessful)
            return BadRequest(result.Message);

        return Ok(result.Result);
    }

    [HttpGet("manage/")]
    public async Task<IActionResult> GetManagedServices()
    {
        var personId = User.FindFirstValue("PersonId");

        var result = await _getServicesUseCase.ExecuteAsync();

        if (!result.WasSuccessful)
            return BadRequest(result.Message);

        return Ok(result.Result!.Where(s => s.Contacts.Any(c => c.PersonId.ToString() == personId && c.Position == BusinessConstants.ContactPosition.Manager)));
    }


    [HttpDelete("manage/{id:guid}")]
    public async Task<IActionResult> DeleteService(Guid id)
    {
        var personId = User.FindFirstValue("PersonId");

        var result = await _deleteServiceUseCase.ExecuteAsync(new DeleteServiceDto{PersonId= personId, ServiceId = id });

        if (!result.WasSuccessful)
            return BadRequest(result.Message);

        return Ok(result.Result!);
    }

    [HttpPut("manage/")]
    public async Task<IActionResult> UpdateService(LimitedTourServicePutDto dto)
    {
        var personId = User.FindFirstValue("PersonId");

        var result = await _limitedUpdateServiceUseCase.ExecuteAsync(dto, personId);

        if (!result.WasSuccessful)
            return BadRequest(result.Message);

        return Ok(result.Result!);
    }
}
