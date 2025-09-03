using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aplication.DTOs.Services;

public class UpdateTourServiceDto
{
    public Guid Id { get; set; }
    public string? Description { get; set; }
    public string? Location { get; set; }
    public Guid? TourServiceTypeId { get; set; }
}
