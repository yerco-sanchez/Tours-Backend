using Aplication.DTOs.User_Management;
using Aplication.DTOs.UserData;
using Domain.Entities.PersonalData;
using Domain.Entities.UserData;
using Domain.Interfaces.Repositories.UserData;

namespace Aplication.Mappers;

public static class UserMappers
{
    public static User ToUser(this RegisterUserDto dto, Guid personId)
    {
        return new User
        {
            UserName = dto.UserName,
            Email = dto.Email,
            PersonId = personId
        };
    }

    public static RegisterUserDto ToRegisterUserDto(this RegisterByAdminDto dto, string password)
    {
        return new RegisterUserDto
        {
            UserName = dto.UserName,
            Email = dto.Email,
            DateOfBirth = dto.DateOfBirth,
            FirstNames = dto.FirstNames,
            Gender = dto.Gender,
            MaternalLastName = dto.MaternalLastName,
            PaternalLastName = dto.PaternalLastName,
            Password = password
        };
    }

    public static UserCreatedDto ToUserCreatedDto(this User user, Person person, string role)
    {
        return new UserCreatedDto
        { 
            UserName = user.UserName ?? "",
            FirstNames = person.FirstNames,
            MaternalLastName = person.MaternalLastName,
            PaternalLastName = person.PaternalLastName,
            Email = user.Email,
            Role = role
        };
    }

    public static UserLogedDataDto ToLogedDto(this User user, string role, string token)
    {
        return new UserLogedDataDto
        {
            Id = user.Id,
            PersonId = user.PersonId,
            UserName = user.UserName!,
            Email = user.Email!,
            FirstNames = user.Person.FirstNames,
            FullName = user.Person.FullName,
            Role = role,
            Token = token
        };
    }

    public static UserGetDto ToGetDto(this User user, IUserRepository userRepository)
    {
        var roles = userRepository.GetRolesAsync(user);
        return new UserGetDto
        {
            Id = user.Id,
            UserName = user.UserName ?? "",
            Role = roles.Result.Count > 0 ? roles.Result[0] : "",
            Email = user.Email ?? "",
            FullName = user.Person.FullName,
            isActive = user.IsActive,
        };
    }
}
