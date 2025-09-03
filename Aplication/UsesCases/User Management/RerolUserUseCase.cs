using Aplication.DTOs.User_Management;
using Aplication.Interfaces.UnitsOfWork;
using Aplication.Mappers;
using Aplication.Validators;
using Domain.Entities.ActionResponse;
using Domain.Entities.UserData;
using Domain.Interfaces.Repositories.UserData;

namespace Aplication.UsesCases.User_Management;

public class RerolUserUseCase
{

    private readonly IUserRepository _userRepository;
    private readonly IRoleRepository _roleRepository;
    private readonly IDbContextUnitOfWork _dbContextUnitOfWork;

    public RerolUserUseCase(IUserRepository userRepository, IRoleRepository roleRepository, IDbContextUnitOfWork dbContextUnitOfWork)
    {
        _userRepository = userRepository;
        _roleRepository = roleRepository;
        _dbContextUnitOfWork = dbContextUnitOfWork;
    }

    public async Task<ActionResponse<ReroledUserDto>> ExecuteAsync(RerolUserPostDto dto)
    {
        var validatedIdUserResult = await dto.userId.GetIdValidatedEntity(_userRepository);

        if (!validatedIdUserResult.WasSuccessful)
            return validatedIdUserResult.ChangeNullActionResponseType<User, ReroledUserDto>();


        var roleValidation = await _roleRepository.RoleExist(dto.NewRole);

        if (!roleValidation.WasSuccessful)
            return roleValidation.ChangeNullActionResponseType<bool, ReroledUserDto>();

        await _dbContextUnitOfWork.BeginTransactionAsync();

        try
        {

            var rerolResult = await _userRepository.RerolUser(validatedIdUserResult.Result!, dto.NewRole);

            if (!rerolResult.WasSuccessful)
            {
                await _dbContextUnitOfWork.RollbackAsync();
                return validatedIdUserResult.ChangeNullActionResponseType<User, ReroledUserDto>();
            }

            await _dbContextUnitOfWork.CommitAsync();

            return new ActionResponse<ReroledUserDto>
            {
                Result = new ReroledUserDto
                {
                    NewRole = dto.NewRole,
                    UserName = validatedIdUserResult.Result!.UserName!,
                }
            };
        }
        catch (Exception ex)
        {

            return new ActionResponse<ReroledUserDto>
            {
                WasSuccessful = false,
                ResultCode = ResultCode.InputError,
                Message = $"Error inesperado al reasignar rol al usuario {ex.Message}."
            };
        }
    }
}