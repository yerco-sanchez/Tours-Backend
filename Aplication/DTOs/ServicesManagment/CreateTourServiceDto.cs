using Aplication.DTOs.ServicesManagment;

namespace Aplication.DTOs.Services;

public class CreateTourServiceDto : LimitedTourServicePostDto
{
    public Guid? PersonId { get; set; }
}

