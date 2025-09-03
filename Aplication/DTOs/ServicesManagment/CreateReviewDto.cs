using Aplication.DTOs.ServicesManagment;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aplication.DTOs.Services;

public class CreateReviewDto : ReviewPostDto
{
    public Guid PersonId { get; set; }
}
