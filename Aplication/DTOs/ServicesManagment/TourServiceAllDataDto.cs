using Domain.Entities.DeparturesData;
using Domain.Entities.ServicesData;
using Domain.Entities.SuppliersData;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aplication.DTOs.ServicesManagment;

public class TourServiceAllDataDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = null!;
    public string TourServiceType { get; set; } = null!;
    public string Supplier { get; set; } = null!;
    public string? Description { get; set; }
    public string? Location { get; set; }
    public  ICollection<PhotoBasicDataDto> Photos { get; set; } = [];
    public  ICollection<ReviewBasicDataDto> Reviews { get; set; } = [];
    public ICollection<ServiceContactGetDto> Contacts { get; set; } = [];
}
