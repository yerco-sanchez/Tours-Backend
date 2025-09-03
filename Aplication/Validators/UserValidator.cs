using Domain.Entities.ActionResponse;
using Domain.Entities.UserData;
using Domain.Interfaces.Repositories.UserData;

namespace Aplication.Validators;

public static class UserValidator
{
    public static async Task<ActionResponse<User>> ValidateUniqueUserName(this string UserName, IUserRepository repository, Guid? omitedGuid = null)
    {
        var existingUser = await repository.GetAsync(u => u.UserName == UserName);
        if (existingUser.WasSuccessful && (omitedGuid == null || existingUser.Result!.Id != omitedGuid))
            return new ActionResponse<User>
            {
                Message = "El UserName ya se encuentra registrado en el sistema.",
                WasSuccessful = false,
                ResultCode = ResultCode.DatabaseError,
            };

        return new ActionResponse<User>
        {
            ResultCode = ResultCode.Ok,
            Result = existingUser.Result
        };
    }
}
