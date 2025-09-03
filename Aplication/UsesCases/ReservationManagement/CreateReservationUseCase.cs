using Aplication.DTOs.ReservationManagement;
using Domain.Constants;
using Domain.Entities.ActionResponse;
using Domain.Entities.DeparturesData;
using Domain.Interfaces.Repositories.Departures;
using Domain.Interfaces.Repositories.PersonalData;

namespace Aplication.UsesCases.ReservationManagement;

public class CreateReservationUseCase
{
    private readonly IReservationRepository _reservationRepo;
    private readonly IDepartureRepository _departureRepo;
    private readonly ICustomerRepository _customerRepository;

    public CreateReservationUseCase(
        IReservationRepository reservationRepo,
        IDepartureRepository departureRepo,
        ICustomerRepository customerRepository)
    {
        _reservationRepo = reservationRepo;
        _departureRepo = departureRepo;
        _customerRepository = customerRepository;
    }

    public async Task<ActionResponse<ReservationDto>> ExecuteAsync(CreateReservationDto dto, string? personId)
    {

        if(dto.PeopleCount <= 0)
            return new ActionResponse<ReservationDto>
            {
                WasSuccessful = false,
                Message = "La cantidad de cupos reservados debe ser mayor a 0",
                ResultCode = ResultCode.NotFound
            };

        // Verificar salida
        var departureResponse = await _departureRepo.GetAsync(dto.DepartureId);
        if (!departureResponse.WasSuccessful || departureResponse.Result == null)
            return new ActionResponse<ReservationDto>
            {
                WasSuccessful = false,
                Message = "Salida no encontrada",
                ResultCode = ResultCode.NotFound
            };

        var departure = departureResponse.Result;

        // Verificar capacidad disponible
        var totalReserved = (await _reservationRepo.GetAsync()).Result?
            .Where(r => r.DepartureId == departure.Id && r.Status != BusinessConstants.ReservationStatus.Cancelled)
            .Sum(r => r.PeopleCount) ?? 0;

        var availableCapacity = departure.MaxCapacity - totalReserved;

        if (availableCapacity < dto.PeopleCount)
            return new ActionResponse<ReservationDto>
            {
                WasSuccessful = false,
                Message = $"No hay capacidad suficiente. Disponible: {availableCapacity}, Solicitado: {dto.PeopleCount}"
            };

        // Verificar salida
        var customerResponse = await _customerRepository.GetAsync(c => c.PersonId.ToString() == (personId ?? ""));
        if (!customerResponse.WasSuccessful || customerResponse.Result == null)
            return new ActionResponse<ReservationDto>
            {
                WasSuccessful = false,
                Message = "Cliente no encontrado",
                ResultCode = ResultCode.NotFound
            };


        // Crear reserva
        var reservation = new Reservation
        {
            CustomerId = customerResponse.Result.Id,
            DepartureId = dto.DepartureId,
            ReservationDate = DateTime.UtcNow,
            PeopleCount = dto.PeopleCount,
            TotalPrice = departure.Price * dto.PeopleCount,
            Status = BusinessConstants.ReservationStatus.Pending
        };

        var result = await _reservationRepo.AddAsync(reservation);

        if (!result.WasSuccessful)
            return new ActionResponse<ReservationDto>
            {
                WasSuccessful = false,
                Message = result.Message
            };


        var reservationResponse = new ReservationDto
        {
            PeopleCount = result.Result.PeopleCount,
            ReservationId = result.Result.Id,
            Status = result.Result.Status
        };

        return new ActionResponse<ReservationDto>
            {
                WasSuccessful = true,
                Result = reservationResponse
        };
    }
}
