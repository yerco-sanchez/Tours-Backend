using Aplication.DTOs.User_Management;
using Aplication.DTOs.UserData;
using Aplication.UsesCases.Register;
using Aplication.UsesCases.User_Management;
using Azure.Core;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.UserData;
[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private readonly RegisterUserUseCase _registerUserUseCase;
    private readonly RegisterByAdminUseCase _registerByAdminUseCase;
    private readonly GetUsersUseCase _getUsersUseCase;
    private readonly ResetPasswordUseCase _resetPasswordUseCase;
    private readonly ChangeActiveUserFieldUseCase _changeActiveUserFieldUseCase;
    private readonly RerolUserUseCase _rerolUserUseCase;

    public UserController(
        RegisterUserUseCase registerUserUseCase,
        RegisterByAdminUseCase registerByAdminUseCase,
        GetUsersUseCase getUsersUseCase,
        ResetPasswordUseCase resetPasswordUseCase,
        ChangeActiveUserFieldUseCase changeActiveUserFieldUseCase,
        RerolUserUseCase rerolUserUseCase)
    {
        _registerUserUseCase = registerUserUseCase;
        _registerByAdminUseCase = registerByAdminUseCase;
        _getUsersUseCase = getUsersUseCase;
        _resetPasswordUseCase = resetPasswordUseCase;
        _changeActiveUserFieldUseCase = changeActiveUserFieldUseCase;
        _rerolUserUseCase = rerolUserUseCase;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _getUsersUseCase.ExecuteAsync();

        if (!result.WasSuccessful)
            return BadRequest(result.Message);

        return Ok(result.Result);
    }

    [HttpPost("autoregister")]
    [AllowAnonymous]
    public async Task<IActionResult> Register(RegisterUserDto request)
    {
        var result = await _registerUserUseCase.ExecuteAsync(request);

        if (!result.WasSuccessful)
            return BadRequest(result.Message);

        return Ok(result.Result);
    }

    [HttpPost("register")]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> RegisterByAdmin(RegisterByAdminDto request)
    {
        var result = await _registerByAdminUseCase.ExecuteAsync(request);

        if (!result.WasSuccessful)
            return BadRequest(result.Message);

        return Ok(result.Result);
    }

    [HttpPost("reset-password/{userId:guid}")]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> ResetPassword(Guid userId)
    {
        var result = await _resetPasswordUseCase.ExecuteAsync(userId);

        if (!result.WasSuccessful)
            return BadRequest(result.Message);

        return Ok(result.Result);
    }

    [HttpDelete("{userId:guid}")]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> LogicDelete(Guid userId)
    {
        var result = await _changeActiveUserFieldUseCase.ExecuteAsync(userId, false);

        if (!result.WasSuccessful)
            return BadRequest(result.Message);

        return Ok(result.Result);
    }

    [HttpPost("restore/{userId:guid}")]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> RestoreUserRegister(Guid userId)
    {
        var result = await _changeActiveUserFieldUseCase.ExecuteAsync(userId, true);

        if (!result.WasSuccessful)
            return BadRequest(result.Message);

        return Ok(result.Result);
    }

    [HttpPost("set-role")]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> SetRole(RerolUserPostDto dto)
    {
        var result = await _rerolUserUseCase.ExecuteAsync(dto);

        if (!result.WasSuccessful)
            return BadRequest(result.Message);

        return Ok(result.Result);
    }
}