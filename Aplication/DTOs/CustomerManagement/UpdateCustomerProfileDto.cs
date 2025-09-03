
namespace Aplication.DTOs.CustomerManagement;

public class UpdateCustomerProfileDto
{
    public Guid CustomerId { get; set; }

    public string? FirstNames { get; set; }
    public string? PaternalLastName { get; set; }
    public string? MaternalLastName { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public string? Gender { get; set; }
    public string? Remarks { get; set; }

    public List<string>? Phones { get; set; }
    public List<string>? Emails { get; set; }
    public List<string>? Addresses { get; set; }
}