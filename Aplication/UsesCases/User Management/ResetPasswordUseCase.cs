using Aplication.DTOs.User_Management;
using Aplication.DTOs.UserData;
using Aplication.Interfaces.UnitsOfWork;
using Aplication.Mappers;
using Aplication.Validators;
using Domain.Constants;
using Domain.Entities.ActionResponse;
using Domain.Entities.UserData;
using Domain.Interfaces.Repositories.PersonalData;
using Domain.Interfaces.Repositories.UserData;

namespace Aplication.UsesCases.User_Management;

public class ResetPasswordUseCase
{
    private readonly IUserRepository _userRepository;
    private readonly IPersonRepository _personRepository;
    private readonly ICountryRepository _countryRepository;
    private readonly IDbContextUnitOfWork _dbContextUnitOfWork;

    public ResetPasswordUseCase(IUserRepository userRepository, IPersonRepository personRepository, ICountryRepository countryRepository, IDbContextUnitOfWork dbContextUnitOfWork)
    {
        _userRepository = userRepository;
        _personRepository = personRepository;
        _countryRepository = countryRepository;
        _dbContextUnitOfWork = dbContextUnitOfWork;
    }

    public async Task<ActionResponse<PasswordResetDto>> ExecuteAsync(Guid userId)
    {
        var idValidationResult = await userId.GetIdValidatedEntity(_userRepository);

        if (!idValidationResult.WasSuccessful)
            return idValidationResult.ChangeNullActionResponseType<User, PasswordResetDto>();

        var userRole = await _userRepository.GetRole(idValidationResult.Result!);

        if (string.IsNullOrEmpty(userRole.Result))
            return new ActionResponse<PasswordResetDto>
            {
                WasSuccessful = false,
                ResultCode = ResultCode.DatabaseError,
                Message = "El usuario debe tener un rol asignado para generar su contraseña por defecto.",
            };
        
        var password = BusinessConstants.DefaultPasswords[userRole.Result!];


        if (string.IsNullOrEmpty(password))
            return new ActionResponse<PasswordResetDto>
            {
                WasSuccessful = false,
                ResultCode = ResultCode.DatabaseError,
                Message = "No se pudo generar la contraseña por defecto.",
            };

        var resetPasswordResult = await _userRepository.SetPassword(idValidationResult.Result!, BusinessConstants.DefaultPasswords[userRole.Result]);

        if (!resetPasswordResult.WasSuccessful)
            return resetPasswordResult.ChangeNullActionResponseType<bool, PasswordResetDto>();

        return new ActionResponse<PasswordResetDto>
        {
            Result = new PasswordResetDto
            {
                NewPassword = password,
                UserName = idValidationResult.Result!.UserName!,
                Role = userRole.Result
            }
        };
    }
}
