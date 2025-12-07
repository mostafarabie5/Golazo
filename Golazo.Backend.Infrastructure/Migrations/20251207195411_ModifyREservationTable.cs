using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Golazo.Backend.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ModifyREservationTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CreditCardNumber",
                table: "Reservations",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "PinNumber",
                table: "Reservations",
                type: "character varying(10)",
                maxLength: 10,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreditCardNumber",
                table: "Reservations");

            migrationBuilder.DropColumn(
                name: "PinNumber",
                table: "Reservations");
        }
    }
}
