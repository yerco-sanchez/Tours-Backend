
using Domain.Entities.ActionResponse;
using Domain.Entities.DeparturesData;
using Domain.Interfaces.Repositories.Departures;

namespace Aplication.UsesCases.ReservationManagement;

public class GetAllReservationsUseCase
{
    private readonly IReservationRepository _reservationRepo;

    public GetAllReservationsUseCase(IReservationRepository reservationRepo)
    {
        _reservationRepo = reservationRepo;
    }

    public async Task<ActionResponse<IEnumerable<Reservation>>> ExecuteAsync()
    {
        return await _reservationRepo.GetAsync();
    }
}
