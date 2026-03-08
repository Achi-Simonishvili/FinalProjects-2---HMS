using HMS.Domain.Entities;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using System.Text;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace HMS.Infrastructure.Persistence
{
    public class AppDbContext : IdentityDbContext<ApplicationUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<ReservationRoom>()
                .HasKey(rr => new { rr.ReservationId, rr.RoomId });

            modelBuilder.Entity<Manager>()
                .HasIndex(m => m.PersonalNumber).IsUnique();
            modelBuilder.Entity<Manager>()
                .HasIndex(m => m.Email).IsUnique();
            modelBuilder.Entity<Guest>()
                .HasIndex(g => g.PersonalNumber).IsUnique();
            modelBuilder.Entity<Guest>()
                .HasIndex(g => g.PhoneNumber).IsUnique();

            modelBuilder.Entity<Hotel>().Property(h => h.Name).IsRequired();
            modelBuilder.Entity<Hotel>().Property(h => h.Country).IsRequired();
            modelBuilder.Entity<Hotel>().Property(h => h.City).IsRequired();
            modelBuilder.Entity<Hotel>().Property(h => h.Address).IsRequired();
            modelBuilder.Entity<Room>().Property(r => r.Name).IsRequired();
            modelBuilder.Entity<Room>().Property(r => r.Price)
                .HasColumnType("decimal(10,2)");
            modelBuilder.Entity<Manager>().Property(m => m.FirstName).IsRequired();
            modelBuilder.Entity<Manager>().Property(m => m.LastName).IsRequired();
            modelBuilder.Entity<Manager>().Property(m => m.PersonalNumber).IsRequired();
            modelBuilder.Entity<Manager>().Property(m => m.Email).IsRequired();
            modelBuilder.Entity<Guest>().Property(g => g.FirstName).IsRequired();
            modelBuilder.Entity<Guest>().Property(g => g.LastName).IsRequired();
            modelBuilder.Entity<Guest>().Property(g => g.PersonalNumber).IsRequired();
            modelBuilder.Entity<Guest>().Property(g => g.PhoneNumber).IsRequired();

            modelBuilder.Entity<Manager>()
                .HasOne(m => m.Hotel)
                .WithMany(h => h.Managers)
                .HasForeignKey(m => m.HotelId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ApplicationUser>(e => e.ToTable("Users"));
            modelBuilder.Entity<IdentityRole>(e => e.ToTable("Roles"));
            modelBuilder.Entity<IdentityUserRole<string>>(e => e.ToTable("UserRoles"));
            modelBuilder.Entity<IdentityUserClaim<string>>(e => e.ToTable("UserClaims"));
            modelBuilder.Entity<IdentityUserLogin<string>>(e => e.ToTable("UserLogins"));
            modelBuilder.Entity<IdentityRoleClaim<string>>(e => e.ToTable("RoleClaims"));
            modelBuilder.Entity<IdentityUserToken<string>>(e => e.ToTable("UserTokens"));

        
            modelBuilder.Entity<Hotel>().HasData(
                new Hotel
                {
                    Id = Guid.Parse("7B59E834-CEB7-4EDA-971E-2213962765F5"),
                    Name = "Radisson Blu",
                    Rating = 5,
                    Country = "Georgia",
                    City = "Tbilisi",
                    Address = "Rose Revolution Square 1"
                },
                new Hotel
                {
                    Id = Guid.Parse("2A319409-5D8C-4B2B-B00C-967B9702B2F2"),
                    Name = "Marriott Tbilisi",
                    Rating = 4,
                    Country = "Georgia",
                    City = "Tbilisi",
                    Address = "Rustaveli Avenue 13"
                },
                new Hotel
                {
                    Id = Guid.Parse("347FE356-D140-4D7E-A9CA-5D81DDF1E65E"),
                    Name = "Sheraton Batumi",
                    Rating = 5,
                    Country = "Georgia",
                    City = "Batumi",
                    Address = "Ninoshvili Street 28"
                },
                new Hotel
                {
                    Id = Guid.Parse("D3BEDD98-ED92-42C9-B876-466AC427FCED"),
                    Name = "Holiday Inn Kutaisi",
                    Rating = 3,
                    Country = "Georgia",
                    City = "Kutaisi",
                    Address = "Tsminda Nino Street 5"
                }
            );

            modelBuilder.Entity<Room>().HasData(
                new Room { Id = Guid.Parse("A040ECD7-2551-4D00-BE6E-14E6496C8FEB"), Name = "Standard Room", Price = 120.00m, HotelId = Guid.Parse("7B59E834-CEB7-4EDA-971E-2213962765F5") },
                new Room { Id = Guid.Parse("E78C0F0B-BF77-4EA7-9201-5B37C7FDFA12"), Name = "Deluxe Suite", Price = 250.00m, HotelId = Guid.Parse("7B59E834-CEB7-4EDA-971E-2213962765F5") },
                new Room { Id = Guid.Parse("B558E012-0932-4D38-B156-745F57DB4428"), Name = "Executive Suite", Price = 380.00m, HotelId = Guid.Parse("7B59E834-CEB7-4EDA-971E-2213962765F5") },
                new Room { Id = Guid.Parse("34AFEECD-89F4-4523-8777-928703ACEBAF"), Name = "Presidential Suite", Price = 750.00m, HotelId = Guid.Parse("7B59E834-CEB7-4EDA-971E-2213962765F5") },

                new Room { Id = Guid.Parse("000669E4-7954-4B0C-8792-B8DA8DAB4431"), Name = "Standard Room", Price = 100.00m, HotelId = Guid.Parse("2A319409-5D8C-4B2B-B00C-967B9702B2F2") },
                new Room { Id = Guid.Parse("AD02CEC1-B946-43DD-9F43-4A963FF9D683"), Name = "Deluxe Room", Price = 180.00m, HotelId = Guid.Parse("2A319409-5D8C-4B2B-B00C-967B9702B2F2") },
                new Room { Id = Guid.Parse("77F35B71-F0CC-435E-A0C8-A92E4435B4D0"), Name = "Junior Suite", Price = 260.00m, HotelId = Guid.Parse("2A319409-5D8C-4B2B-B00C-967B9702B2F2") },

                new Room { Id = Guid.Parse("E16D78DC-6537-4EBE-ABD9-22532EBDC94A"), Name = "Sea View Room", Price = 220.00m, HotelId = Guid.Parse("347FE356-D140-4D7E-A9CA-5D81DDF1E65E") },
                new Room { Id = Guid.Parse("41D22FD1-CFA2-4E48-9184-B1C977B3C3A4"), Name = "Deluxe Sea View", Price = 320.00m, HotelId = Guid.Parse("347FE356-D140-4D7E-A9CA-5D81DDF1E65E") },
                new Room { Id = Guid.Parse("9ECE5448-09F0-4CC6-8883-41ABE47E673B"), Name = "Penthouse Suite", Price = 600.00m, HotelId = Guid.Parse("347FE356-D140-4D7E-A9CA-5D81DDF1E65E") },

                new Room { Id = Guid.Parse("A308C982-92DF-4A5F-9913-CA27AD5F456E"), Name = "Standard Room", Price = 80.00m, HotelId = Guid.Parse("D3BEDD98-ED92-42C9-B876-466AC427FCED") },
                new Room { Id = Guid.Parse("27F06BDA-D070-4D5C-804B-7BE1005B10FE"), Name = "Superior Room", Price = 120.00m, HotelId = Guid.Parse("D3BEDD98-ED92-42C9-B876-466AC427FCED") }
            );
        }

        public DbSet<Hotel> Hotels { get; set; }
        public DbSet<Room> Rooms { get; set; }
        public DbSet<Manager> Managers { get; set; }
        public DbSet<Guest> Guests { get; set; }
        public DbSet<Reservation> Reservations { get; set; }
        public DbSet<ReservationRoom> ReservationRooms { get; set; }
        public DbSet<ApplicationUser> ApplicationUsers { get; set; }
    }
}
