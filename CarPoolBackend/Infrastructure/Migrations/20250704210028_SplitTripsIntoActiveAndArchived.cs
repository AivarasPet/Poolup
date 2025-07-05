using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Carpool.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SplitTripsIntoActiveAndArchived : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "active_trip_entity_id",
                table: "trip_reservation",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "active_trip",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    driver_id = table.Column<int>(type: "integer", nullable: false),
                    creation_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    departure_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    price = table.Column<double>(type: "double precision", nullable: false),
                    car_id = table.Column<int>(type: "integer", nullable: false),
                    total_seats = table.Column<int>(type: "integer", nullable: false),
                    taken_seats = table.Column<int>(type: "integer", nullable: false),
                    description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    status = table.Column<byte>(type: "smallint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_active_trip", x => x.id);
                    table.ForeignKey(
                        name: "fk_active_trip__user_driver_id",
                        column: x => x.driver_id,
                        principalTable: "user",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_active_trip_car_car_id",
                        column: x => x.car_id,
                        principalTable: "car",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "archived_trip",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    driver_id = table.Column<int>(type: "integer", nullable: false),
                    creation_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    departure_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    price = table.Column<double>(type: "double precision", nullable: false),
                    car_id = table.Column<int>(type: "integer", nullable: false),
                    total_seats = table.Column<int>(type: "integer", nullable: false),
                    taken_seats = table.Column<int>(type: "integer", nullable: false),
                    description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    status = table.Column<byte>(type: "smallint", nullable: false),
                    archived_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_archived_trip", x => x.id);
                    table.ForeignKey(
                        name: "fk_archived_trip__user_driver_id",
                        column: x => x.driver_id,
                        principalTable: "user",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_archived_trip_car_car_id",
                        column: x => x.car_id,
                        principalTable: "car",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "active_trip_amenity",
                columns: table => new
                {
                    trip_id = table.Column<int>(type: "integer", nullable: false),
                    amenity_value_id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_active_trip_amenity", x => new { x.trip_id, x.amenity_value_id });
                    table.ForeignKey(
                        name: "fk_active_trip_amenity__active_trip_trip_id",
                        column: x => x.trip_id,
                        principalTable: "active_trip",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_active_trip_amenity_amenity_value_amenity_value_id",
                        column: x => x.amenity_value_id,
                        principalTable: "amenity_value",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "active_trip_location",
                columns: table => new
                {
                    trip_id = table.Column<int>(type: "integer", nullable: false),
                    location_id = table.Column<int>(type: "integer", nullable: false),
                    priority = table.Column<byte>(type: "smallint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_active_trip_location", x => new { x.trip_id, x.location_id });
                    table.ForeignKey(
                        name: "fk_active_trip_location_active_trip_trip_id",
                        column: x => x.trip_id,
                        principalTable: "active_trip",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_active_trip_location_location_location_id",
                        column: x => x.location_id,
                        principalTable: "location",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "archived_trip_amenity",
                columns: table => new
                {
                    trip_id = table.Column<int>(type: "integer", nullable: false),
                    amenity_value_id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_archived_trip_amenity", x => new { x.trip_id, x.amenity_value_id });
                    table.ForeignKey(
                        name: "fk_archived_trip_amenity__archived_trip_trip_id",
                        column: x => x.trip_id,
                        principalTable: "archived_trip",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_archived_trip_amenity_amenity_value_amenity_value_id",
                        column: x => x.amenity_value_id,
                        principalTable: "amenity_value",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "archived_trip_location",
                columns: table => new
                {
                    trip_id = table.Column<int>(type: "integer", nullable: false),
                    location_id = table.Column<int>(type: "integer", nullable: false),
                    priority = table.Column<byte>(type: "smallint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_archived_trip_location", x => new { x.trip_id, x.location_id });
                    table.ForeignKey(
                        name: "fk_archived_trip_location_archived_trip_trip_id",
                        column: x => x.trip_id,
                        principalTable: "archived_trip",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_archived_trip_location_location_location_id",
                        column: x => x.location_id,
                        principalTable: "location",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "archived_trip_reservation",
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
                    table.PrimaryKey("PK_archived_trip_reservation", x => x.id);
                    table.ForeignKey(
                        name: "fk_archived_trip_reservation__user_user_id",
                        column: x => x.user_id,
                        principalTable: "user",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_archived_trip_reservation_archived_trip_trip_id",
                        column: x => x.trip_id,
                        principalTable: "archived_trip",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_trip_reservation_active_trip_entity_id",
                table: "trip_reservation",
                column: "active_trip_entity_id");

            migrationBuilder.CreateIndex(
                name: "ix_active_trip_car_id",
                table: "active_trip",
                column: "car_id");

            migrationBuilder.CreateIndex(
                name: "IX_active_trip_departure_date",
                table: "active_trip",
                column: "departure_date");

            migrationBuilder.CreateIndex(
                name: "IX_active_trip_departure_date_status",
                table: "active_trip",
                columns: new[] { "departure_date", "status" });

            migrationBuilder.CreateIndex(
                name: "ix_active_trip_driver_id",
                table: "active_trip",
                column: "driver_id");

            migrationBuilder.CreateIndex(
                name: "IX_active_trip_status",
                table: "active_trip",
                column: "status");

            migrationBuilder.CreateIndex(
                name: "ix_active_trip_amenity_amenity_value_id",
                table: "active_trip_amenity",
                column: "amenity_value_id");

            migrationBuilder.CreateIndex(
                name: "ix_active_trip_location_location_id",
                table: "active_trip_location",
                column: "location_id");

            migrationBuilder.CreateIndex(
                name: "IX_archived_trip_archived_date",
                table: "archived_trip",
                column: "archived_date");

            migrationBuilder.CreateIndex(
                name: "ix_archived_trip_car_id",
                table: "archived_trip",
                column: "car_id");

            migrationBuilder.CreateIndex(
                name: "IX_archived_trip_departure_date",
                table: "archived_trip",
                column: "departure_date");

            migrationBuilder.CreateIndex(
                name: "ix_archived_trip_driver_id",
                table: "archived_trip",
                column: "driver_id");

            migrationBuilder.CreateIndex(
                name: "IX_archived_trip_driver_id_departure_date",
                table: "archived_trip",
                columns: new[] { "driver_id", "departure_date" });

            migrationBuilder.CreateIndex(
                name: "ix_archived_trip_amenity_amenity_value_id",
                table: "archived_trip_amenity",
                column: "amenity_value_id");

            migrationBuilder.CreateIndex(
                name: "ix_archived_trip_location_location_id",
                table: "archived_trip_location",
                column: "location_id");

            migrationBuilder.CreateIndex(
                name: "ix_archived_trip_reservation_trip_id",
                table: "archived_trip_reservation",
                column: "trip_id");

            migrationBuilder.CreateIndex(
                name: "IX_archived_trip_reservation_trip_id_user_id",
                table: "archived_trip_reservation",
                columns: new[] { "trip_id", "user_id" });

            migrationBuilder.CreateIndex(
                name: "ix_archived_trip_reservation_user_id",
                table: "archived_trip_reservation",
                column: "user_id");

            migrationBuilder.AddForeignKey(
                name: "fk_trip_reservation__active_trip_active_trip_entity_id",
                table: "trip_reservation",
                column: "active_trip_entity_id",
                principalTable: "active_trip",
                principalColumn: "id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_trip_reservation__active_trip_active_trip_entity_id",
                table: "trip_reservation");

            migrationBuilder.DropTable(
                name: "active_trip_amenity");

            migrationBuilder.DropTable(
                name: "active_trip_location");

            migrationBuilder.DropTable(
                name: "archived_trip_amenity");

            migrationBuilder.DropTable(
                name: "archived_trip_location");

            migrationBuilder.DropTable(
                name: "archived_trip_reservation");

            migrationBuilder.DropTable(
                name: "active_trip");

            migrationBuilder.DropTable(
                name: "archived_trip");

            migrationBuilder.DropIndex(
                name: "ix_trip_reservation_active_trip_entity_id",
                table: "trip_reservation");

            migrationBuilder.DropColumn(
                name: "active_trip_entity_id",
                table: "trip_reservation");
        }
    }
}
