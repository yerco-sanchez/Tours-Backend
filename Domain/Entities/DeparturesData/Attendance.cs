using Domain.Entities.Base;
using Domain.Entities.PersonalData;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.DeparturesData;

public class Attendance : BaseEntity
{
    [Required]
    public Guid CustomerId { get; set; }
    [ForeignKey(nameof(CustomerId))]
    public virtual Customer? Customer { get; set; } = null!;

    [Required]
    public Guid ReservationId { get; set; }
    [ForeignKey(nameof(ReservationId))]
    public virtual Reservation? Reservation { get; set; } = null!;

    [MaxLength(500)]
    public string? Remarks { get; set; }
}
