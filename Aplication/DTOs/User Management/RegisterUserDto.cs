using Domain.Entities.Base;
using Domain.Entities.PersonalData;
using System.ComponentModel.DataAnnotations;

namespace Aplication.DTOs.UserData;

public class RegisterUserDto
{
    public string UserName { get; set; } = null!;
    [EmailAddress]
    public string Email { get; set; } = null!;
    public string Password { get; set; } = null!;
    public string FirstNames { get; set; } = null!;
    public string? PaternalLastName { get; set; }
    public string MaternalLastName { get; set; } = null!;
    public DateTime? DateOfBirth { get; set; }
    public string? Gender { get; set; }

}
