using Aplication.DTOs.DepartureManagement;
using Aplication.DTOs.ReservationManagement;
using Domain.Entities.DeparturesData;

namespace Aplication.Mappers;

public static class DepartureMappers
{
    public static DepartureGetDto ToDepartureGetDto(this Departure departure)
    {
        return new DepartureGetDto
        {
            DepartureId = departure.Id,
            TourServiceId = departure.TourServiceId,
            ServiceName = departure.TourService?.Name ?? string.Empty,
            Location = departure.TourService?.Location ?? string.Empty,
            StartDate = departure.StartDate,
            EndDate = departure.EndDate,
            MaxCapacity = departure.MaxCapacity,
            Price = departure.Price,
            Status = departure.Status,
            Reservations = departure.Reservations?.Select(r => r.ToReservationGetDto()).ToList() ?? new List<ReservationGetDto>()
        };
    }

    public static ReservationGetDto ToReservationGetDto(this Reservation reservation)
    {
        return new ReservationGetDto
        {
            ReservationId = reservation.Id,
            CustomerId = reservation.CustomerId,
            CustomerFullName = reservation.Customer?.Person != null ? reservation.Customer.Person.FullName : string.Empty,
            ReservationDate = reservation.ReservationDate,
            PeopleCount = reservation.PeopleCount,
            TotalPrice = reservation.TotalPrice,
            Status = reservation.Status,
            Payments = reservation.Payments?.Select(p => p.ToPaymentGetDto()).ToList() ?? new List<PaymentGetDto>()
        };
    }

    public static PaymentGetDto ToPaymentGetDto(this Payment payment)
    {
        return new PaymentGetDto
        {
            PaymentId = payment.Id,
            Date = payment.Date,
            Amount = payment.Amount,
            Concept = payment.Concept,
            ReceiptUri = payment.ReceiptUri,
            Status = payment.Status
        };
    }
}
