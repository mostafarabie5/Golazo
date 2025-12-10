using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Golazo.Backend.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class addUniqueIndexToReservation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Reservations_MatchId_SeatId",
                table: "Reservations",
                columns: new[] { "MatchId", "SeatId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Reservations_MatchId_SeatId",
                table: "Reservations");
        }
    }
}
