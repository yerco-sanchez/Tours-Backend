using Domain.Entities.ActionResponse;
using Domain.Entities.DeparturesData;
using Domain.Entities.ServicesData;
using Domain.Interfaces.Repositories.Generics;
using Domain.Interfaces.Repositories.ServicesData;
using Infraestruture.Data;
using Infrastructure.Repositories.Generics;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.Services;

public class TourServiceRepository : GenericRepository<TourService>, ITourServiceRepository
{
    private readonly AppDbContext _context;

    public TourServiceRepository( AppDbContext context) : base(context)
    {
        _context = context;
    }

    public override async Task<ActionResponse<IEnumerable<TourService>>> GetAsync(bool includeDeleteds = true)
    {
        return new ActionResponse<IEnumerable<TourService>>()
        {
            WasSuccessful = true,
            Result = await _context.TourServices
                                        .Where(e => e.IsActive)
                                        .Include(s => s.Photos)
                                        .Include(ts => ts.Supplier)
                                        .Include(s => s.TourServiceType)
                                        .Include(s => s.Reviews)
                                            .ThenInclude(r => r.Person)
                                        .Include(s => s.Supplier)
                                            .ThenInclude(s => s.Contacts)
                                                .ThenInclude(s => s.Person)
                                                    .ThenInclude(s => s.Phones)
                                        .Include(s => s.Supplier)
                                            .ThenInclude(s => s.Contacts)
                                                .ThenInclude(s => s.Person)
                                                    .ThenInclude(s => s.Emails)
                                        .Where(s => s.IsActive || includeDeleteds)
                                        .ToListAsync()
        };
    }   



    public override async Task<ActionResponse<TourService>> GetAsync(Guid id, bool includeDeleteds = true)
    {
        var data = await _context.TourServices
            .Include(ts => ts.Photos)
            .Include(ts => ts.Supplier)
            .Include(s => s.TourServiceType)
            .Include(ts => ts.Reviews)
            .ThenInclude(r => r.Person)
            .Include(s => s.Supplier)
                .ThenInclude(s => s.Contacts)
                    .ThenInclude(s => s.Person)
                        .ThenInclude(s => s.Phones)
            .Include(s => s.Supplier)
                .ThenInclude(s => s.Contacts)
                    .ThenInclude(s => s.Person)
                        .ThenInclude(s => s.Emails)
            .FirstOrDefaultAsync(ts => ts.Id == id && (ts.IsActive || includeDeleteds));

        if (data == null)
            return new ActionResponse<TourService>
            {
                WasSuccessful = false,
                Message = "Registro no encontrado.",
                ResultCode = ResultCode.NotFound
            };

        return new ActionResponse<TourService>
        {
            WasSuccessful = true,
            Result = data
        };
    }

}
