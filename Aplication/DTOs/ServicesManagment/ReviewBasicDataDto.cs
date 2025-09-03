using Domain.Entities.PersonalData;
using Domain.Entities.ServicesData;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Aplication.DTOs.ServicesManagment;

public class ReviewBasicDataDto
{
    public Guid PersonId { get; set; }
    public string PersonFullName { get; set; } = null!;
    public string? Comment { get; set; }
    public DateTime ReviewDate { get; set; }
    public int Rating { get; set; }
}
