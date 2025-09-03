using System.ComponentModel.DataAnnotations;

namespace Aplication.DTOs.User_Management;

public class UserCreatedDto
{
    public string UserName { get; set; } = null!;
    public string? Email { get; set; } = null!;
    public string FirstNames { get; set; } = null!;
    public string? PaternalLastName { get; set; }
    public string MaternalLastName { get; set; } = null!;
    public string Role { get; set; } = null!;
}
