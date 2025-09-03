
using Aplication.DTOs.ReservationManagement;
using Domain.Constants;
using Domain.Entities.ActionResponse;
using Domain.Entities.DeparturesData;
using Domain.Interfaces.Repositories.Departures;

namespace Aplication.UsesCases.ReservationManagement;

public class UpdateReservationUseCase
{
    private readonly IReservationRepository _reservationRepo;
    private readonly IDepartureRepository _departureRepo;

    public UpdateReservationUseCase(
        IReservationRepository reservationRepo,
        IDepartureRepository departureRepo)
    {
        _reservationRepo = reservationRepo;
        _departureRepo = departureRepo;
    }

    public async Task<ActionResponse<Reservation>> ExecuteAsync(UpdateReservationDto dto)
    {
        // Verificar reserva existe
        var reservationResponse = await _reservationRepo.GetAsync(dto.ReservationId);
        if (!reservationResponse.WasSuccessful || reservationResponse.Result == null)
            return new ActionResponse<Reservation>
            {
                WasSuccessful = false,
                Message = "Reserva no encontrada",
                ResultCode = ResultCode.NotFound
            };

        var reservation = reservationResponse.Result;

        // Verificar salida existe
        var departureResponse = await _departureRepo.GetAsync(reservation.DepartureId);
        if (!departureResponse.WasSuccessful || departureResponse.Result == null)
            return new ActionResponse<Reservation>
            {
                WasSuccessful = false,
                Message = "Salida no encontrada",
                ResultCode = ResultCode.NotFound
            };

        var departure = departureResponse.Result;

        // Verificar disponibilidad para nueva cantidad
        var newPeopleCount = dto.PeopleCount;
        var oldPeopleCount = reservation.PeopleCount;
        var delta = newPeopleCount - oldPeopleCount;

        if (delta > 0)
        {
            // Reservar más cupos → verificar disponibilidad
            var totalReserved = (await _reservationRepo.GetAsync()).Result?
                .Where(r => r.DepartureId == departure.Id && r.Status != BusinessConstants.ReservationStatus.Cancelled)
                .Sum(r => r.PeopleCount) ?? 0;

            var availableCapacity = departure.MaxCapacity - totalReserved;

            if (availableCapacity < delta)
                return new ActionResponse<Reservation>
                {
                    WasSuccessful = false,
                    Message = $"No hay capacidad suficiente. Disponible: {availableCapacity}, Solicitado extra: {delta}"
                };
        }

        // Actualizar reserva
        reservation.PeopleCount = newPeopleCount;
        reservation.TotalPrice = departure.Price * newPeopleCount;

        var updateResult = await _reservationRepo.UpdateAsync(reservation);

        return updateResult;
    }
}
