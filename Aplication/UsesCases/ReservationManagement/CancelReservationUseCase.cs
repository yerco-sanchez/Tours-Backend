
using Domain.Constants;
using Domain.Entities.ActionResponse;
using Domain.Entities.DeparturesData;
using Domain.Interfaces.Repositories.Departures;

namespace Aplication.UsesCases.ReservationManagement;

public class CancelReservationUseCase
{
    private readonly IReservationRepository _reservationRepo;

    public CancelReservationUseCase(IReservationRepository reservationRepo)
    {
        _reservationRepo = reservationRepo;
    }

    public async Task<ActionResponse<Reservation>> ExecuteAsync(Guid reservationId)
    {
        var reservationResponse = await _reservationRepo.GetAsync(reservationId);
        if (!reservationResponse.WasSuccessful || reservationResponse.Result == null)
            return new ActionResponse<Reservation>
            {
                WasSuccessful = false,
                Message = "Reserva no encontrada",
                ResultCode = ResultCode.NotFound
            };

        var reservation = reservationResponse.Result;
        reservation.Status = BusinessConstants.ReservationStatus.Cancelled;

        return await _reservationRepo.UpdateAsync(reservation);
    }
}
