using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aplication.DTOs.Services;

public class CreateServiceCompositionDto
{
    public Guid ServiceId { get; set; }
    public Guid SubserviceId { get; set; }
    public int DayOrder { get; set; }
    public int Order { get; set; }
}
