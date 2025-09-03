
namespace Aplication.DTOs.ServicesManagment;

public class ServiceContactGetDto
{
    public Guid PersonId { get; set; }
    public string FullName { get; set; } = null!;
    public string Phone { get; set; } = null;
    public string Email { get; set; } = null!;
    public string Position { get; set; } = null!;
}
