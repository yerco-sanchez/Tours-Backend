namespace Aplication.DTOs.User_Management;

public class PasswordResetDto
{
    public string UserName { get; set; } = null!;
    public string Role { get; set; } = null!;
    public string NewPassword { get; set; } = null!;
}
