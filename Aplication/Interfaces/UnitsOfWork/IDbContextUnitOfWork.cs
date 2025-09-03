using Domain.Entities.PersonalData;
using Domain.Interfaces.Repositories.Generics;

namespace Aplication.Interfaces.UnitsOfWork;

public interface IDbContextUnitOfWork : IDisposable
{
    Task BeginTransactionAsync();
    Task CommitAsync();
    Task RollbackAsync();

    Task<int> SaveChangesAsync();

}