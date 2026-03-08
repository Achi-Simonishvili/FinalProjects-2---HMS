namespace HMS.Application.DTOs.Reservations
{
    public record ReservationDto(
        Guid Id,
        DateTime CheckInDate,
        DateTime CheckOutDate,
        int GuestId,
        List<Guid> RoomIds
    );
}