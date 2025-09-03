using Aplication.DTOs.User_Management;
using Aplication.Mappers;
using Domain.Constants;
using Domain.Entities.ActionResponse;
using Domain.Entities.UserData;
using Domain.Interfaces.Repositories.UserData;
using Microsoft.AspNetCore.Identity;

namespace Aplication.UsesCases.Register;


public class RegisterByAdminUseCase
{
    private readonly RegisterUserUseCase _registerUserUseCase;
    private readonly IRoleRepository _roleRepository;

    public RegisterByAdminUseCase(RegisterUserUseCase registerUserUseCase, IRoleRepository roleRepository)
    {
        _registerUserUseCase = registerUserUseCase;
        _roleRepository = roleRepository;
    }

    public async Task<ActionResponse<UserCreatedDto>> ExecuteAsync(RegisterByAdminDto dto)
    {
        var roleValidation = await _roleRepository.RoleExist(dto.Role);

        if (!roleValidation.WasSuccessful)
            return roleValidation.ChangeNullActionResponseType<bool, UserCreatedDto>();


        var password = BusinessConstants.DefaultPasswords[dto.Role];

        if (password == null)
            return new ActionResponse<UserCreatedDto>
            {
                WasSuccessful = false,
                ResultCode = ResultCode.InputError,
                Message = "Error inesperado al obtener la contraseña por defecto del rol."
            };

        return await _registerUserUseCase.ExecuteAsync(dto.ToRegisterUserDto(password), dto.Role);
    }
}