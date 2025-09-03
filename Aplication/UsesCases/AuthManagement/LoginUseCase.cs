using System.Security.Claims;
using Aplication.DTOs.User_Management;
using Aplication.Mappers;
using Aplication.Services;
using Domain.Entities.ActionResponse;
using Domain.Entities.UserData;
using Domain.Interfaces.Repositories.UserData;

namespace Aplication.UsesCases.Auth;

public class LoginUseCase
{
    private readonly IUserRepository _userRepository;
    private readonly ITokenService _tokenService;

    public LoginUseCase(IUserRepository userRepository, ITokenService tokenService)
    {
        _userRepository = userRepository;
        _tokenService = tokenService;
    }

    public async Task<ActionResponse<UserLogedDataDto>> ExecuteAsync(string userName, string password)
    {
        var userResult = await _userRepository.FindByName(userName);
        if (!userResult.WasSuccessful || userResult.Result == null)
            return new ActionResponse<UserLogedDataDto>
            {
                WasSuccessful = false,
                Message = "Usuario no encontrado",
                ResultCode = ResultCode.NotFound
            };

        var user = userResult.Result;

        if (!userResult.Result.IsActive)
            return new ActionResponse<UserLogedDataDto>
            {
                WasSuccessful = false,
                Message = "Usuario deshabilitado",
                ResultCode = ResultCode.NotFound
            };

        var verifyResult = await _userRepository.VerifyUser(user, password);
        if (!verifyResult.WasSuccessful)
            return new ActionResponse<UserLogedDataDto>
            {
                WasSuccessful = false,
                Message = "Contraseña incorrecta",
                ResultCode = ResultCode.NotFound
            };


        var userFullDataResult = await _userRepository.GetFullData(userResult.Result!.Id);

        if (!userFullDataResult.WasSuccessful)
            return new ActionResponse<UserLogedDataDto>
            {
                WasSuccessful = false,
                Message = "Error al obtener la información completa del usuario",
                ResultCode = ResultCode.DatabaseError
            };

        var rolesResult = await _userRepository.GetRolesAsync(user);

        var rolesClaims = new List<Claim>();
        if (rolesResult != null && rolesResult.Any())
        {
            rolesClaims.AddRange(rolesResult.Select(role => new Claim(ClaimTypes.Role, role)));
        }

        var rol = rolesResult != null && rolesResult.Count > 0 ? rolesResult[0] : "";

        var tokenResult = await _tokenService.GenerateTokenAsync(userFullDataResult.Result!, rolesClaims);

        var userLogedDto = userFullDataResult.Result!.ToLogedDto(rol, tokenResult.Result ?? "");


        return new ActionResponse<UserLogedDataDto>
        {
            WasSuccessful = true,
            ResultCode = ResultCode.Ok,
            Result = userLogedDto
        };
    }
}
