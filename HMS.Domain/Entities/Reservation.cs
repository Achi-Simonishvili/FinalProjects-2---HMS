namespace HMS.Domain.Entities
{
    public class Reservation
    {
        public Guid Id { get; set; }
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public int GuestId { get; set; }

        public Guest Guest { get; set; }
        public List<ReservationRoom> ReservationRooms { get; set; } = new List<ReservationRoom>();
    }
}
