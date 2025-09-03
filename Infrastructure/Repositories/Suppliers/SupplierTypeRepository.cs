using Domain.Entities.SuppliersData;
using Domain.Interfaces.Repositories.Generics;
using Domain.Interfaces.Repositories.Suppliers;
using Infrastructure.Repositories.Generics;


namespace Infrastructure.Repositories.Suppliers;

public class SupplierTypeRepository : BasicRepository<SupplierType>, ISupplierTypeRepository
{
    public SupplierTypeRepository(IGenericRepository<SupplierType> repository) : base(repository)
    {
    }
}
