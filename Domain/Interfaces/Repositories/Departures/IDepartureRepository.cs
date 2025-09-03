using Domain.Entities.DeparturesData;
using Domain.Interfaces.Repositories.Generics;
using Domain.Entities.ActionResponse;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Domain.Interfaces.Repositories.Departures;

public interface IDepartureRepository : IGenericRepository<Departure>
{
    Task<ActionResponse<List<Departure>>> GetDeparturesByServiceIdAsync(Guid tourServiceId);
}
