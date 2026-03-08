namespace HMS.Domain.Entities
{
    public class Guest
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string PersonalNumber { get; set; }
        public string PhoneNumber { get; set; }

        public List<Reservation> Reservations { get; set; } = new List<Reservation>();
    }

}
