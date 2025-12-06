using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Golazo.Backend.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class modifyseatstadium : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Seats_StadiumId_Code",
                table: "Seats");

            migrationBuilder.DropColumn(
                name: "Code",
                table: "Seats");

            migrationBuilder.RenameColumn(
                name: "Capacity",
                table: "Stadiums",
                newName: "SeatsPerRow");

            migrationBuilder.AddColumn<int>(
                name: "NumberOfRows",
                table: "Stadiums",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "RowNumber",
                table: "Seats",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "SeatNumber",
                table: "Seats",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Seats_StadiumId_RowNumber_SeatNumber",
                table: "Seats",
                columns: new[] { "StadiumId", "RowNumber", "SeatNumber" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Seats_StadiumId_RowNumber_SeatNumber",
                table: "Seats");

            migrationBuilder.DropColumn(
                name: "NumberOfRows",
                table: "Stadiums");

            migrationBuilder.DropColumn(
                name: "RowNumber",
                table: "Seats");

            migrationBuilder.DropColumn(
                name: "SeatNumber",
                table: "Seats");

            migrationBuilder.RenameColumn(
                name: "SeatsPerRow",
                table: "Stadiums",
                newName: "Capacity");

            migrationBuilder.AddColumn<string>(
                name: "Code",
                table: "Seats",
                type: "character varying(10)",
                maxLength: 10,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_Seats_StadiumId_Code",
                table: "Seats",
                columns: new[] { "StadiumId", "Code" },
                unique: true);
        }
    }
}
