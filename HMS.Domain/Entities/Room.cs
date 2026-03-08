namespace HMS.Domain.Entities
{
    public class Room
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public Guid HotelId { get; set; }

        public Hotel Hotel { get; set; }
        public List<ReservationRoom> ReservationRooms { get; set; } = new List<ReservationRoom>();
    }
}