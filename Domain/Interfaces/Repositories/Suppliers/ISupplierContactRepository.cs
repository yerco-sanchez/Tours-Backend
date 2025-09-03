using Domain.Entities.SuppliersData;
using Domain.Interfaces.Repositories.Generics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Interfaces.Repositories.Suppliers;

public interface ISupplierContactRepository : IGenericRepository<SupplierContact>
{
}
