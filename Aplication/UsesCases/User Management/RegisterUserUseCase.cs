using Aplication.DTOs.User_Management;
using Aplication.DTOs.UserData;
using Aplication.Interfaces.UnitsOfWork;
using Aplication.Mappers;
using Aplication.Validators;
using Domain.Entities.ActionResponse;
using Domain.Entities.PersonalData;
using Domain.Entities.UserData;
using Domain.Interfaces.Repositories.PersonalData;
using Domain.Interfaces.Repositories.UserData;

namespace Aplication.UsesCases.Register;

public class RegisterUserUseCase
{
    private readonly IUserRepository _userRepository;
    private readonly IPersonRepository _personRepository;
    private readonly ICountryRepository _countryRepository;
    private readonly IDbContextUnitOfWork _dbContextUnitOfWork;

    public RegisterUserUseCase(IUserRepository userRepository, IPersonRepository personRepository, ICountryRepository countryRepository, IDbContextUnitOfWork dbContextUnitOfWork)
    {
        _userRepository = userRepository;
        _personRepository = personRepository;
        _countryRepository = countryRepository;
        _dbContextUnitOfWork = dbContextUnitOfWork;
    }

    public async Task<ActionResponse<UserCreatedDto>> ExecuteAsync(RegisterUserDto dto, string role = "Cliente")
    {
        var uniqueUserNameValidationResult = await dto.UserName.ValidateUniqueUserName(_userRepository);

        if (!uniqueUserNameValidationResult.WasSuccessful)
            return uniqueUserNameValidationResult.ChangeNullActionResponseType<User, UserCreatedDto>();


        Person person = dto.ToPerson();

        var modelValidationResult = person.TryValidateModel();

        if (!modelValidationResult.WasSuccessful)
            return modelValidationResult.ChangeNullActionResponseType<Person, UserCreatedDto>();

        await _dbContextUnitOfWork.BeginTransactionAsync();

        try
        {
            var createPersonResult = await _personRepository.AddAsync(person);

            if (!createPersonResult.WasSuccessful)
            {
                await _dbContextUnitOfWork.RollbackAsync();
                return createPersonResult.ChangeNullActionResponseType<Person, UserCreatedDto>();
            }

            
            User user = dto.ToUser(createPersonResult.Result!.Id);

            var createUserResult = await _userRepository.AddAsync(user, dto.Password);

            if (!createUserResult.WasSuccessful)
            {
                await _dbContextUnitOfWork.RollbackAsync();
                return createUserResult.ChangeNullActionResponseType<User, UserCreatedDto>();
            }

            var asignRoleResult = await _userRepository.AssignRole(createUserResult.Result!, role);

            if (!asignRoleResult.WasSuccessful)
            {
                await _dbContextUnitOfWork.RollbackAsync();
                return asignRoleResult.ChangeNullActionResponseType<User, UserCreatedDto>();
            }


            await _dbContextUnitOfWork.CommitAsync();

            return new ActionResponse<UserCreatedDto>
            {
                WasSuccessful = true,
                Message = "Usuario registrado correctamente.",
                ResultCode = ResultCode.Ok,
                Result = createUserResult.Result!.ToUserCreatedDto(createPersonResult.Result!, role)
            };

        }
        catch (Exception ex)
        {
            await _dbContextUnitOfWork.RollbackAsync();

            return new ActionResponse<UserCreatedDto>
            {
                WasSuccessful = false,
                Message = "Error inesperado al guardar los registros del usuario: " + ex.Message,
                ResultCode = ResultCode.DatabaseError,
            };
        }
    }
}