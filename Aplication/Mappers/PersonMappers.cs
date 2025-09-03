using Aplication.DTOs.ServicesManagment;
using Aplication.DTOs.UserData;
using Domain.Entities.PersonalData;
using Domain.Entities.SuppliersData;

namespace Aplication.Mappers;

public static class PersonMappers
{
    public static Person ToPerson(this RegisterUserDto dto)
    {
        return new Person()
        {
            FirstNames = dto.FirstNames,
            PaternalLastName = dto.PaternalLastName,
            MaternalLastName = dto.MaternalLastName,
            Gender = dto.Gender,
            DateOfBirth = dto.DateOfBirth
        };
    }
}
