using Domain.Entities.SuppliersData;
using Domain.Interfaces.Repositories.Generics;
using Domain.Interfaces.Repositories.Suppliers;
using Infrastructure.Repositories.Generics;


namespace Infrastructure.Repositories.Suppliers;

public class SupplierContactRepository : BasicRepository<SupplierContact>, ISupplierContactRepository
{
    public SupplierContactRepository(IGenericRepository<SupplierContact> repository) : base(repository)
    {
    }
}
