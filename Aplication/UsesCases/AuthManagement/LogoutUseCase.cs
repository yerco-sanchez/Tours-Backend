using Domain.Entities.ActionResponse;
using System.Security.Claims;

namespace Aplication.UsesCases.Auth;

public class LogoutUseCase
{
    public Task<ActionResponse<string>> ExecuteAsync(ClaimsPrincipal user)
    {
        return Task.FromResult(new ActionResponse<string>
        {
            WasSuccessful = true,
            ResultCode = ResultCode.Ok,
        });
    }
}
