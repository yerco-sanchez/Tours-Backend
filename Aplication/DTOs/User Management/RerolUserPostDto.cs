namespace Aplication.DTOs.User_Management;

public class RerolUserPostDto
{
    public Guid userId { get; set; }
    public string NewRole { get; set; } = null!;
}

