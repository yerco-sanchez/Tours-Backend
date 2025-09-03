using Domain.Entities.DeparturesData;
using Domain.Interfaces.Repositories.Departures;
using Domain.Interfaces.Repositories.Generics;
using Infrastructure.Repositories.Generics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories.Departures;

public class AttendanceRepository : BasicRepository<Attendance>, IAttendanceRepository
{
    public AttendanceRepository(IGenericRepository<Attendance> repository) : base(repository)
    {
    }
}
