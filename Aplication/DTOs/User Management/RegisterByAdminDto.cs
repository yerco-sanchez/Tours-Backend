
using Aplication.DTOs.UserData;
using System.ComponentModel.DataAnnotations;

namespace Aplication.DTOs.User_Management;

public class RegisterByAdminDto
{
    public string UserName { get; set; } = null!;
    [EmailAddress]
    public string Email { get; set; } = null!;
    public string FirstNames { get; set; } = null!;
    public string? PaternalLastName { get; set; }
    public string MaternalLastName { get; set; } = null!;
    public DateTime? DateOfBirth { get; set; }
    public string? Gender { get; set; }
    public string Role { get; set; } = null!;
}

