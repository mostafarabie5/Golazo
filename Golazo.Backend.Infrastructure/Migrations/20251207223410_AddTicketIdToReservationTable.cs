using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Golazo.Backend.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddTicketIdToReservationTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "TicketId",
                table: "Reservations",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TicketId",
                table: "Reservations");
        }
    }
}
