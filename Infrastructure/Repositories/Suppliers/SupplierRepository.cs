using Domain.Entities.ActionResponse;
using Domain.Entities.ServicesData;
using Domain.Entities.SuppliersData;
using Domain.Interfaces.Repositories.Generics;
using Domain.Interfaces.Repositories.Suppliers;
using Infraestruture.Data;
using Infrastructure.Repositories.Generics;
using Microsoft.EntityFrameworkCore;



namespace Infrastructure.Repositories.Suppliers;

public class SupplierRepository : GenericRepository<Supplier>, ISupplierRepository
{
    private readonly AppDbContext _context;

    public SupplierRepository(AppDbContext context) : base(context)
    {
        _context = context;
    }


    public override async Task<ActionResponse<IEnumerable<Supplier>>> GetAsync(bool includeDeleteds = false)
    {
        return new ActionResponse<IEnumerable<Supplier>>()
        {
            WasSuccessful = true,
            Result = await _context.Suppliers
                                        .Include(s => s.Contacts)
                                            .ThenInclude(s => s.Person)
                                                .ThenInclude(s => s.Phones)
                                        .Include(s => s.Contacts)
                                            .ThenInclude(s => s.Person)
                                                .ThenInclude(s => s.Emails)
                                        .Where(s => s.IsActive || includeDeleteds)
                                        .ToListAsync()
        };
    }

}
