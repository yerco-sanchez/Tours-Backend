using Aplication.DTOs.ReservationManagement;
using Aplication.UsesCases.ReservationManagement;
using Domain.Entities.ActionResponse;
using Domain.Entities.DeparturesData;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Api.Controllers.ReservationManagement;

[ApiController]
[Route("api/[controller]")]
public class ReservationsController : ControllerBase
{
    private readonly CreateReservationUseCase _createReservation;
    private readonly UpdateReservationUseCase _updateReservation;
    private readonly CancelReservationUseCase _cancelReservation;
    private readonly ManageAttendanceUseCase _manageAttendance;
    private readonly GetReservationByIdUseCase _getReservationById;
    private readonly GetAllReservationsUseCase _getAllReservations;

    public ReservationsController(
        CreateReservationUseCase createReservation,
        UpdateReservationUseCase updateReservation,
        CancelReservationUseCase cancelReservation,
        ManageAttendanceUseCase manageAttendance,
        GetReservationByIdUseCase getReservationById,
        GetAllReservationsUseCase getAllReservations
    )
    {
        _createReservation = createReservation;
        _updateReservation = updateReservation;
        _cancelReservation = cancelReservation;
        _manageAttendance = manageAttendance;
        _getReservationById = getReservationById;
        _getAllReservations = getAllReservations;
    }

    // Crear una reserva
    [HttpPost]
    public async Task<ActionResult<Reservation>> Create([FromBody] CreateReservationDto dto)
    {
            var personId = User.FindFirstValue("PersonId");
            var response = await _createReservation.ExecuteAsync(dto, personId);
        if (response.WasSuccessful)
            return Ok(response.Result);

        return BadRequest(response.Message);
    }

    // Actualizar una reserva
    [HttpPut]
    public async Task<ActionResult<ActionResponse<Reservation>>> Update([FromBody] UpdateReservationDto dto)
    {
        var response = await _updateReservation.ExecuteAsync(dto);
        if (response.WasSuccessful)
            return Ok(response.Result);

        return BadRequest(response.Message);
    }

    // 📌 Cancelar una reserva
    [HttpPost("cancel")]
    public async Task<ActionResult<ActionResponse<Reservation>>> Cancel([FromBody] CancelReservationDto dto)
    {
        var response = await _cancelReservation.ExecuteAsync(dto.ReservationId);
        if (response.WasSuccessful)
            return Ok(response.Result);

        return BadRequest(response.Message);
    }

    // 📌 Gestionar asistencia
    [HttpPost("attendance")]
    public async Task<ActionResult<ActionResponse<Reservation>>> ManageAttendance([FromBody] ManageAttendanceDto dto)
    {
        var response = await _manageAttendance.ExecuteAsync(dto);
        if (response.WasSuccessful)
            return Ok(response.Result);

        return BadRequest(response.Message);
    }

    // 📌 Obtener reserva por idManagerOfTourServiceValidator
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ActionResponse<Reservation>>> GetById(Guid id)
    {
        var response = await _getReservationById.ExecuteAsync(id);
        if (response.WasSuccessful)
            return Ok(response.Result);

        return BadRequest(response.Message);
    }

    // 📌 Obtener todas las reservas
    [HttpGet]
    public async Task<ActionResult<ActionResponse<IEnumerable<Reservation>>>> GetAll()
    {
        var response = await _getAllReservations.ExecuteAsync();
        if (response.WasSuccessful)
            return Ok(response.Result);

        return BadRequest(response.Message);
    }
}
