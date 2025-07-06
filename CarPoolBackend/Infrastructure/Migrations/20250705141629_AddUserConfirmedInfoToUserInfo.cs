using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Carpool.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddUserConfirmedInfoToUserInfo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "trip_amenity");

            migrationBuilder.DropTable(
                name: "trip_location");

            migrationBuilder.DropTable(
                name: "trip_reservation");

            migrationBuilder.DropTable(
                name: "trip");

            migrationBuilder.AddColumn<bool>(
                name: "user_confirmed_info",
                table: "user_info",
                type: "boolean",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "user_confirmed_info",
                table: "user_info");

            migrationBuilder.CreateTable(
                name: "trip",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    car_id = table.Column<int>(type: "integer", nullable: false),
                    driver_id = table.Column<int>(type: "integer", nullable: false),
                    creation_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    departure_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    price = table.Column<double>(type: "double precision", nullable: false),
                    status = table.Column<byte>(type: "smallint", nullable: false),
                    taken_seats = table.Column<int>(type: "integer", nullable: false),
                    total_seats = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_trip", x => x.id);
                    table.ForeignKey(
                        name: "fk_trip__user_driver_id",
                        column: x => x.driver_id,
                        principalTable: "user",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_trip_car_car_id",
                        column: x => x.car_id,
                        principalTable: "car",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "trip_amenity",
                columns: table => new
                {
                    trip_id = table.Column<int>(type: "integer", nullable: false),
                    amenity_value_id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_trip_amenity", x => new { x.trip_id, x.amenity_value_id });
                    table.ForeignKey(
                        name: "fk_trip_amenity__trip_trip_id",
                        column: x => x.trip_id,
                        principalTable: "trip",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_trip_amenity_amenity_value_amenity_value_id",
                        column: x => x.amenity_value_id,
                        principalTable: "amenity_value",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "trip_location",
                columns: table => new
                {
                    trip_id = table.Column<int>(type: "integer", nullable: false),
                    location_id = table.Column<int>(type: "integer", nullable: false),
                    priority = table.Column<byte>(type: "smallint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_trip_location", x => new { x.trip_id, x.location_id });
                    table.ForeignKey(
                        name: "fk_trip_location__trip_trip_id",
                        column: x => x.trip_id,
                        principalTable: "trip",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_trip_location_location_location_id",
                        column: x => x.location_id,
                        principalTable: "location",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "trip_reservation",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    trip_id = table.Column<int>(type: "integer", nullable: false),
                    user_id = table.Column<int>(type: "integer", nullable: false),
                    message_id = table.Column<long>(type: "bigint", nullable: false),
                    reservation_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    seats = table.Column<int>(type: "integer", nullable: false),
                    status = table.Column<byte>(type: "smallint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_trip_reservation", x => x.id);
                    table.ForeignKey(
                        name: "fk_trip_reservation__trip_trip_id",
                        column: x => x.trip_id,
                        principalTable: "trip",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_trip_reservation__user_user_id",
                        column: x => x.user_id,
                        principalTable: "user",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_trip_car_id",
                table: "trip",
                column: "car_id");

            migrationBuilder.CreateIndex(
                name: "ix_trip_driver_id",
                table: "trip",
                column: "driver_id");

            migrationBuilder.CreateIndex(
                name: "ix_trip_amenity_amenity_value_id",
                table: "trip_amenity",
                column: "amenity_value_id");

            migrationBuilder.CreateIndex(
                name: "ix_trip_location_location_id",
                table: "trip_location",
                column: "location_id");

            migrationBuilder.CreateIndex(
                name: "ix_trip_reservation_trip_id",
                table: "trip_reservation",
                column: "trip_id");

            migrationBuilder.CreateIndex(
                name: "ix_trip_reservation_user_id",
                table: "trip_reservation",
                column: "user_id");
        }
    }
}
