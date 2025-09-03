namespace Aplication.DTOs.CustomerManagement;

public class RegisterCustomerDto
{
    public string IdentificationDocument { get; set; } = null!;
    public string FirstNames { get; set; } = null!;
    public string? PaternalLastName { get; set; }
    public string MaternalLastName { get; set; } = null!;
    public DateTime DateOfBirth { get; set; }
    public string Gender { get; set; } = null!;
    public string Nationality { get; set; } = null!;
    public string? Remarks { get; set; }
    public List<string>? Phones { get; set; }
    public List<string>? Emails { get; set; }
    public List<string>? Addresses { get; set; }
}
