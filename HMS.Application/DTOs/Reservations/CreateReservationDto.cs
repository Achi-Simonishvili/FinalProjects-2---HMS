namespace HMS.Application.DTOs.Reservations
{
    public record CreateReservationDto(
        DateTime CheckInDate,
        DateTime CheckOutDate,
        List<Guid> RoomIds
    );
}