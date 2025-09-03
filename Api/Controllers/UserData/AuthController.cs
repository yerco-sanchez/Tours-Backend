using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Aplication.DTOs.UserData;
using Aplication.UsesCases.Auth;
using System.Security.Claims;

namespace Api.Controllers.UserData;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly LoginUseCase _loginUseCase;
    private readonly LogoutUseCase _logoutUseCase;

    public AuthController(LoginUseCase loginUseCase, LogoutUseCase logoutUseCase)
    {
        _loginUseCase = loginUseCase;
        _logoutUseCase = logoutUseCase;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto request)
    {
        var result = await _loginUseCase.ExecuteAsync(request.UserName, request.Password);

        if (!result.WasSuccessful)
            return BadRequest(result.Message);

        return Ok(result.Result);
    }

    [HttpPost("logout")]
    [Authorize]
    public async Task<IActionResult> Logout()
    {
        var result = await _logoutUseCase.ExecuteAsync(User);

        if (!result.WasSuccessful)
            return BadRequest(result.Message);

        return Ok(result.Result);
    }

    [HttpGet]
    public IActionResult GetCurrentUserId()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var role = User.FindFirstValue(ClaimTypes.Role);
        var personId = User.FindFirstValue("PersonId");

        if (string.IsNullOrEmpty(userId))
            return Unauthorized("No se encontró el Id del usuario en el token.");

        return Ok(new { UserId = userId, Role = role, PersonId = personId });
    }
}
