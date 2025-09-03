using Domain.Entities.DeparturesData;
using Domain.Interfaces.Repositories.Departures;
using Domain.Interfaces.Repositories.Generics;
using Infrastructure.Repositories.Generics;


namespace Infrastructure.Repositories.Departures;

public class PaymentRepository : BasicRepository<Payment>, IPaymentRepository
{
    public PaymentRepository(IGenericRepository<Payment> repository) : base(repository)
    {
    }
}
