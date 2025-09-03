using Domain.Entities.DeparturesData;
using Domain.Interfaces.Repositories.Departures;
using Domain.Interfaces.Repositories.Generics;
using Infrastructure.Repositories.Generics;


namespace Infrastructure.Repositories.Departures;

public class ReservationRepository : BasicRepository<Reservation>, IReservationRepository
{
    public ReservationRepository(IGenericRepository<Reservation> repository) : base(repository)
    {
    }
}
