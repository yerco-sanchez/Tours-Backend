using Aplication.DTOs.CustomerManagement;
using Aplication.Interfaces.UnitsOfWork;
using Aplication.UsesCases.CustomerManagement;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.CustomersManagement;

[ApiController]
[Route("api/[controller]")]
public class ManagementCustomerController : ControllerBase
{
    private readonly RegisterCustomerUseCase _registerCustomerUseCase;
    private readonly UpdateCustomerProfileUseCase _updateCustomerProfileUseCase;
    private readonly GetCustomerDetailsUseCase _getCustomerDetailsUseCase;

    public ManagementCustomerController(
        RegisterCustomerUseCase registerCustomerUseCase,
        UpdateCustomerProfileUseCase updateCustomerProfileUseCase,
        GetCustomerDetailsUseCase getCustomerDetailsUseCase)
    {
        _registerCustomerUseCase = registerCustomerUseCase;
        _updateCustomerProfileUseCase = updateCustomerProfileUseCase;
        _getCustomerDetailsUseCase = getCustomerDetailsUseCase;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterCustomerDto dto)
    {
        var result = await _registerCustomerUseCase.ExecuteAsync(dto);

        if (!result.WasSuccessful)
            return BadRequest(result.Message);

        return Ok(result.Result);
    }

    [HttpPut("update-profile")]
    public async Task<IActionResult> UpdateProfile([FromBody] UpdateCustomerProfileDto dto)
    {
        var result = await _updateCustomerProfileUseCase.ExecuteAsync(dto);

        if (!result.WasSuccessful)
            return BadRequest(result.Message);

        return Ok(result.Result);
    }

    [HttpGet("details/{customerId}")]
    public async Task<IActionResult> GetDetails([FromRoute] Guid customerId)
    {
        var dto = new GetCustomerDetailsDto { CustomerId = customerId };
        var result = await _getCustomerDetailsUseCase.ExecuteAsync(dto);

        if (!result.WasSuccessful)
            return NotFound(result.Message);

        return Ok(result.Result);
    }
}