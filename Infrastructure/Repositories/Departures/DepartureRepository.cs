using Domain.Entities.ActionResponse;
using Domain.Entities.DeparturesData;
using Domain.Interfaces.Repositories.Departures;
using Domain.Interfaces.Repositories.Generics;
using Infraestruture.Data;
using Infrastructure.Repositories.Generics;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.Departures;

public class DepartureRepository : BasicRepository<Departure>, IDepartureRepository
{
    private readonly AppDbContext _context;

    public DepartureRepository(IGenericRepository<Departure> repository, AppDbContext context) : base(repository)
    {
        _context = context;
    }
    public async Task<ActionResponse<IEnumerable<Departure>>> GetAsync()
    {
        return new ActionResponse<IEnumerable<Departure>>()
        {
            WasSuccessful = true,
            Result = await _context.Departures.Where(e => e.IsActive).Include(d => d.Reservations).ToListAsync()
        };
    }

    public async Task<ActionResponse<List<Departure>>> GetDeparturesByServiceIdAsync(Guid tourServiceId)
    {
        var departures = await _context.Departures
            .Where(d => d.TourServiceId == tourServiceId && d.IsActive)
            .Include(d => d.Reservations)
                .ThenInclude(r => r.Payments)
            .Include(d => d.Reservations)
                .ThenInclude(r => r.Customer)
                    .ThenInclude(c => c.Person)
            .ToListAsync();

        return new ActionResponse<List<Departure>>
        {
            WasSuccessful = true,
            Result = departures
        };
    }
}
