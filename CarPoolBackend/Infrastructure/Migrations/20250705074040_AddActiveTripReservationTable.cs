using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Carpool.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddActiveTripReservationTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_trip_reservation__active_trip_active_trip_entity_id",
                table: "trip_reservation");

            migrationBuilder.DropIndex(
                name: "ix_trip_reservation_active_trip_entity_id",
                table: "trip_reservation");

            migrationBuilder.DropColumn(
                name: "active_trip_entity_id",
                table: "trip_reservation");

            migrationBuilder.CreateTable(
                name: "active_trip_reservation",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    trip_id = table.Column<int>(type: "integer", nullable: false),
                    user_id = table.Column<int>(type: "integer", nullable: false),
                    seats = table.Column<int>(type: "integer", nullable: false),
                    reservation_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    status = table.Column<byte>(type: "smallint", nullable: false),
                    message_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_active_trip_reservation", x => x.id);
                    table.ForeignKey(
                        name: "fk_active_trip_reservation__user_user_id",
                        column: x => x.user_id,
                        principalTable: "user",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_active_trip_reservation_active_trip_trip_id",
                        column: x => x.trip_id,
                        principalTable: "active_trip",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_active_trip_reservation_trip_id",
                table: "active_trip_reservation",
                column: "trip_id");

            migrationBuilder.CreateIndex(
                name: "IX_active_trip_reservation_trip_id_user_id",
                table: "active_trip_reservation",
                columns: new[] { "trip_id", "user_id" });

            migrationBuilder.CreateIndex(
                name: "ix_active_trip_reservation_user_id",
                table: "active_trip_reservation",
                column: "user_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "active_trip_reservation");

            migrationBuilder.AddColumn<int>(
                name: "active_trip_entity_id",
                table: "trip_reservation",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "ix_trip_reservation_active_trip_entity_id",
                table: "trip_reservation",
                column: "active_trip_entity_id");

            migrationBuilder.AddForeignKey(
                name: "fk_trip_reservation__active_trip_active_trip_entity_id",
                table: "trip_reservation",
                column: "active_trip_entity_id",
                principalTable: "active_trip",
                principalColumn: "id");
        }
    }
}
