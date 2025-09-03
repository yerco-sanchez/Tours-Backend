using Domain.Entities.ActionResponse;
using Domain.Entities.UserData;
using System.Security.Claims;

namespace Aplication.Services;

public interface ITokenService
{
    Task<ActionResponse<string>> GenerateTokenAsync(User user, IEnumerable<Claim> claims);
}
