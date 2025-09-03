using Domain.Entities.ServicesData;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Aplication.DTOs.ServicesManagment;

public class PhotoBasicDataDto
{
    public string Url { get; set; } = null!;
    public string? Description { get; set; }
}
