
using Domain.Entities.ActionResponse;
using Domain.Entities.DeparturesData;
using Domain.Interfaces.Repositories.Departures;

namespace Aplication.UsesCases.ReservationManagement;

public class GetReservationByIdUseCase
{
    private readonly IReservationRepository _reservationRepo;

    public GetReservationByIdUseCase(IReservationRepository reservationRepo)
    {
        _reservationRepo = reservationRepo;
    }

    public async Task<ActionResponse<Reservation>> ExecuteAsync(Guid reservationId)
    {
        return await _reservationRepo.GetAsync(reservationId);
    }
}