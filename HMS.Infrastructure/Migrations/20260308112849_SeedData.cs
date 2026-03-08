using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace HMS.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Hotels",
                columns: new[] { "Id", "Address", "City", "Country", "Name", "Rating" },
                values: new object[,]
                {
                    { new Guid("2a319409-5d8c-4b2b-b00c-967b9702b2f2"), "Rustaveli Avenue 13", "Tbilisi", "Georgia", "Marriott Tbilisi", 4 },
                    { new Guid("347fe356-d140-4d7e-a9ca-5d81ddf1e65e"), "Ninoshvili Street 28", "Batumi", "Georgia", "Sheraton Batumi", 5 },
                    { new Guid("7b59e834-ceb7-4eda-971e-2213962765f5"), "Rose Revolution Square 1", "Tbilisi", "Georgia", "Radisson Blu", 5 },
                    { new Guid("d3bedd98-ed92-42c9-b876-466ac427fced"), "Tsminda Nino Street 5", "Kutaisi", "Georgia", "Holiday Inn Kutaisi", 3 }
                });

            migrationBuilder.InsertData(
                table: "Rooms",
                columns: new[] { "Id", "HotelId", "Name", "Price" },
                values: new object[,]
                {
                    { new Guid("000669e4-7954-4b0c-8792-b8da8dab4431"), new Guid("2a319409-5d8c-4b2b-b00c-967b9702b2f2"), "Standard Room", 100.00m },
                    { new Guid("27f06bda-d070-4d5c-804b-7be1005b10fe"), new Guid("d3bedd98-ed92-42c9-b876-466ac427fced"), "Superior Room", 120.00m },
                    { new Guid("34afeecd-89f4-4523-8777-928703acebaf"), new Guid("7b59e834-ceb7-4eda-971e-2213962765f5"), "Presidential Suite", 750.00m },
                    { new Guid("41d22fd1-cfa2-4e48-9184-b1c977b3c3a4"), new Guid("347fe356-d140-4d7e-a9ca-5d81ddf1e65e"), "Deluxe Sea View", 320.00m },
                    { new Guid("77f35b71-f0cc-435e-a0c8-a92e4435b4d0"), new Guid("2a319409-5d8c-4b2b-b00c-967b9702b2f2"), "Junior Suite", 260.00m },
                    { new Guid("9ece5448-09f0-4cc6-8883-41abe47e673b"), new Guid("347fe356-d140-4d7e-a9ca-5d81ddf1e65e"), "Penthouse Suite", 600.00m },
                    { new Guid("a040ecd7-2551-4d00-be6e-14e6496c8feb"), new Guid("7b59e834-ceb7-4eda-971e-2213962765f5"), "Standard Room", 120.00m },
                    { new Guid("a308c982-92df-4a5f-9913-ca27ad5f456e"), new Guid("d3bedd98-ed92-42c9-b876-466ac427fced"), "Standard Room", 80.00m },
                    { new Guid("ad02cec1-b946-43dd-9f43-4a963ff9d683"), new Guid("2a319409-5d8c-4b2b-b00c-967b9702b2f2"), "Deluxe Room", 180.00m },
                    { new Guid("b558e012-0932-4d38-b156-745f57db4428"), new Guid("7b59e834-ceb7-4eda-971e-2213962765f5"), "Executive Suite", 380.00m },
                    { new Guid("e16d78dc-6537-4ebe-abd9-22532ebdc94a"), new Guid("347fe356-d140-4d7e-a9ca-5d81ddf1e65e"), "Sea View Room", 220.00m },
                    { new Guid("e78c0f0b-bf77-4ea7-9201-5b37c7fdfa12"), new Guid("7b59e834-ceb7-4eda-971e-2213962765f5"), "Deluxe Suite", 250.00m }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: new Guid("000669e4-7954-4b0c-8792-b8da8dab4431"));

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: new Guid("27f06bda-d070-4d5c-804b-7be1005b10fe"));

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: new Guid("34afeecd-89f4-4523-8777-928703acebaf"));

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: new Guid("41d22fd1-cfa2-4e48-9184-b1c977b3c3a4"));

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: new Guid("77f35b71-f0cc-435e-a0c8-a92e4435b4d0"));

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: new Guid("9ece5448-09f0-4cc6-8883-41abe47e673b"));

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: new Guid("a040ecd7-2551-4d00-be6e-14e6496c8feb"));

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: new Guid("a308c982-92df-4a5f-9913-ca27ad5f456e"));

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: new Guid("ad02cec1-b946-43dd-9f43-4a963ff9d683"));

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: new Guid("b558e012-0932-4d38-b156-745f57db4428"));

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: new Guid("e16d78dc-6537-4ebe-abd9-22532ebdc94a"));

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: new Guid("e78c0f0b-bf77-4ea7-9201-5b37c7fdfa12"));

            migrationBuilder.DeleteData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: new Guid("2a319409-5d8c-4b2b-b00c-967b9702b2f2"));

            migrationBuilder.DeleteData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: new Guid("347fe356-d140-4d7e-a9ca-5d81ddf1e65e"));

            migrationBuilder.DeleteData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: new Guid("7b59e834-ceb7-4eda-971e-2213962765f5"));

            migrationBuilder.DeleteData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: new Guid("d3bedd98-ed92-42c9-b876-466ac427fced"));
        }
    }
}
