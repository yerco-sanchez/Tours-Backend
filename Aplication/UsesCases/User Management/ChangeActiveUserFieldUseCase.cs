using Aplication.DTOs.User_Management;
using Aplication.Interfaces.UnitsOfWork;
using Aplication.Mappers;
using Aplication.Validators;
using Domain.Entities.ActionResponse;
using Domain.Entities.UserData;
using Domain.Interfaces.Repositories.UserData;

namespace Aplication.UsesCases.User_Management;

public class ChangeActiveUserFieldUseCase
{

    private readonly IUserRepository _userRepository;
    private readonly IRoleRepository _roleRepository;
    private readonly IDbContextUnitOfWork _dbContextUnitOfWork;

    public ChangeActiveUserFieldUseCase(IUserRepository userRepository, IRoleRepository roleRepository, IDbContextUnitOfWork dbContextUnitOfWork)
    {
        _userRepository = userRepository;
        _roleRepository = roleRepository;
        _dbContextUnitOfWork = dbContextUnitOfWork;
    }

    public async Task<ActionResponse<ChangedActiveUserFieldDto>> ExecuteAsync(Guid idUser, bool newActiveState)
    {
        var validatedIdUserResult = await idUser.GetIdValidatedEntity(_userRepository, true);

        if (!validatedIdUserResult.WasSuccessful)
            return validatedIdUserResult.ChangeNullActionResponseType<User, ChangedActiveUserFieldDto>();

        await _dbContextUnitOfWork.BeginTransactionAsync();

        try
        {
            User user = validatedIdUserResult.Result!;

            if (user.IsActive == newActiveState)
                return new ActionResponse<ChangedActiveUserFieldDto>
                {
                    WasSuccessful = false,
                    ResultCode = ResultCode.InputError,
                    Message = "El nuevo estado de la entidad debe ser diferente a su estado actual."
                };


            user.IsActive = newActiveState;

            var changeActiveUserFieldResult = await _userRepository.UpdateAsync(user);

            if (!changeActiveUserFieldResult.WasSuccessful)
            {
                await _dbContextUnitOfWork.RollbackAsync();
                return validatedIdUserResult.ChangeNullActionResponseType<User, ChangedActiveUserFieldDto>();
            }

            await _dbContextUnitOfWork.CommitAsync();

            return new ActionResponse<ChangedActiveUserFieldDto>
            {
                Result = new ChangedActiveUserFieldDto
                {
                    UserName = validatedIdUserResult.Result!.UserName!,
                    IsActive = newActiveState,
                }
            };
        }
        catch (Exception ex)
        {

            return new ActionResponse<ChangedActiveUserFieldDto>
            {
                WasSuccessful = false,
                ResultCode = ResultCode.InputError,
                Message = $"Error inesperado al cambiar el estado del usuario {ex.Message}."
            };
        }
    }
}