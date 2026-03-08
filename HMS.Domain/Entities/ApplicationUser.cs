using Microsoft.AspNetCore.Identity;


namespace HMS.Domain.Entities
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; }
        public int? ManagerId { get; set; }
        public Manager Manager { get; set; }
        public int? GuestId { get; set; }
        public Guest Guest { get; set; }
    }
}
