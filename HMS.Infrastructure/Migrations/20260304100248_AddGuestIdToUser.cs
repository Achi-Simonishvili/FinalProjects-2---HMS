using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HMS.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddGuestIdToUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "GuestId",
                table: "Users",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_GuestId",
                table: "Users",
                column: "GuestId");

            migrationBuilder.AddForeignKey(
                name: "FK_Users_Guests_GuestId",
                table: "Users",
                column: "GuestId",
                principalTable: "Guests",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Users_Guests_GuestId",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Users_GuestId",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "GuestId",
                table: "Users");
        }
    }
}
