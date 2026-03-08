namespace HMS.Application.DTOs.Reservations
{
    public record UpdateReservationDto(
        Guid Id,
        DateTime CheckInDate,
        DateTime CheckOutDate
    );
}