using Domain.Entities.ActionResponse;
using Domain.Entities.UserData;
using Domain.Interfaces.Repositories.Generics;

namespace Domain.Interfaces.Repositories.UserData;

public interface IRoleRepository : IGenericRepository<Role>
{
    Task<ActionResponse<bool>> RoleExist(string role);
}
