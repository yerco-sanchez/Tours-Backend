using Aplication.DTOs.ServicesManagment;
using Aplication.DTOs.User_Management;
using Aplication.Mappers;
using Aplication.ServicesInterfaces;
using Domain.Entities.ActionResponse;
using Domain.Entities.UserData;
using Domain.Interfaces.Repositories.ServicesData;
using Domain.Interfaces.Repositories.UserData;

namespace Aplication.UsesCases.User_Management;

public class GetUsersUseCase
{
    private readonly IUserRepository _userRepository;

    public GetUsersUseCase(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<ActionResponse<IEnumerable<UserGetDto>>> ExecuteAsync()
    {
        var servicesResponse = await _userRepository.GetAsync();
        if (!servicesResponse.WasSuccessful)
            return new ActionResponse<IEnumerable<UserGetDto>>
            {
                WasSuccessful = false,
                Message = servicesResponse.Message
            };

        var services = servicesResponse.Result!;

        return new ActionResponse<IEnumerable<UserGetDto>>
        {
            Result = services.Select(u => u.ToGetDto(_userRepository))
        };
    }
}
