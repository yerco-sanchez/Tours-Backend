
using Aplication.DTOs.ReservationManagement;
using Domain.Entities.ActionResponse;
using Domain.Entities.DeparturesData;
using Domain.Interfaces.Repositories.Departures;

namespace Aplication.UsesCases.ReservationManagement;

public class ManageAttendanceUseCase
{
    private readonly IReservationRepository _reservationRepo;
    private readonly IAttendanceRepository _attendanceRepo;

    public ManageAttendanceUseCase(
        IReservationRepository reservationRepo,
        IAttendanceRepository attendanceRepo)
    {
        _reservationRepo = reservationRepo;
        _attendanceRepo = attendanceRepo;
    }

    public async Task<ActionResponse<Reservation>> ExecuteAsync(ManageAttendanceDto dto)
    {
        // Verificar que la reserva exista
        var reservationResponse = await _reservationRepo.GetAsync(dto.ReservationId);
        if (!reservationResponse.WasSuccessful || reservationResponse.Result == null)
        {
            return new ActionResponse<Reservation>
            {
                WasSuccessful = false,
                Message = "Reserva no encontrada",
                ResultCode = ResultCode.NotFound
            };
        }

        var reservation = reservationResponse.Result;

        // Buscar asistencia por ReservationId usando predicado
        var attendanceResponse = await _attendanceRepo.GetAsync(a => a.ReservationId == dto.ReservationId);

        if (attendanceResponse.WasSuccessful && attendanceResponse.Result != null)
        {
            // Actualizar asistencia existente
            var attendance = attendanceResponse.Result;
            attendance.Remarks = dto.Attended ? "Asistió" : "No asistió";

            await _attendanceRepo.UpdateAsync(attendance);
        }
        else
        {
            // Crear nueva asistencia
            var newAttendance = new Attendance
            {
                Id = Guid.NewGuid(),
                ReservationId = reservation.Id,
                CustomerId = reservation.CustomerId, // ⚡ Relación con cliente
                Remarks = dto.Attended ? "Asistió" : "No asistió"
            };

            await _attendanceRepo.AddAsync(newAttendance);
            reservation.Attendances.Add(newAttendance);
        }

        var updateResult = await _reservationRepo.UpdateAsync(reservation);
        updateResult.Message = "Asistencia gestionada correctamente";

        return updateResult;
    }
}