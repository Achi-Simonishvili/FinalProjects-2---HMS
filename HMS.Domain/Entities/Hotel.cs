namespace HMS.Domain.Entities
{
    public class Hotel
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public int Rating { get; set; }
        public string Country { get; set; }
        public string City { get; set; }
        public string Address { get; set; }

        public List<Room> Rooms { get; set; } = new List<Room>();
        public List<Manager> Managers { get; set; } = new List<Manager>();
    }
}


