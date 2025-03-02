using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Carpool.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Locations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "destination_address",
                table: "trip");

            migrationBuilder.DropColumn(
                name: "destination_city",
                table: "trip");

            migrationBuilder.DropColumn(
                name: "destination_latitude",
                table: "trip");

            migrationBuilder.DropColumn(
                name: "destination_longitude",
                table: "trip");

            migrationBuilder.DropColumn(
                name: "origin_address",
                table: "trip");

            migrationBuilder.DropColumn(
                name: "origin_city",
                table: "trip");

            migrationBuilder.DropColumn(
                name: "origin_latitude",
                table: "trip");

            migrationBuilder.DropColumn(
                name: "origin_longitude",
                table: "trip");

            migrationBuilder.DropColumn(
                name: "pickup_radius_in_meters",
                table: "trip");

            migrationBuilder.AddColumn<short>(
                name: "departure_location_id",
                table: "trip",
                type: "smallint",
                nullable: false,
                defaultValue: (short)0);

            migrationBuilder.AddColumn<short>(
                name: "destination_location_id",
                table: "trip",
                type: "smallint",
                nullable: false,
                defaultValue: (short)0);

            migrationBuilder.CreateTable(
                name: "location",
                columns: table => new
                {
                    id = table.Column<short>(type: "smallint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    friendly_name = table.Column<string>(type: "character varying(50)", unicode: false, maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_location", x => x.id);
                });

            migrationBuilder.CreateIndex(
                name: "ix_trip_departure_location_id",
                table: "trip",
                column: "departure_location_id");

            migrationBuilder.CreateIndex(
                name: "ix_trip_destination_location_id",
                table: "trip",
                column: "destination_location_id");

            migrationBuilder.CreateIndex(
                name: "IX_location_friendly_name",
                table: "location",
                column: "friendly_name");

            migrationBuilder.AddForeignKey(
                name: "fk_trip_location_departure_location_id",
                table: "trip",
                column: "departure_location_id",
                principalTable: "location",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fk_trip_location_destination_location_id",
                table: "trip",
                column: "destination_location_id",
                principalTable: "location",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_trip_location_departure_location_id",
                table: "trip");

            migrationBuilder.DropForeignKey(
                name: "fk_trip_location_destination_location_id",
                table: "trip");

            migrationBuilder.DropTable(
                name: "location");

            migrationBuilder.DropIndex(
                name: "ix_trip_departure_location_id",
                table: "trip");

            migrationBuilder.DropIndex(
                name: "ix_trip_destination_location_id",
                table: "trip");

            migrationBuilder.DropColumn(
                name: "departure_location_id",
                table: "trip");

            migrationBuilder.DropColumn(
                name: "destination_location_id",
                table: "trip");

            migrationBuilder.AddColumn<string>(
                name: "destination_address",
                table: "trip",
                type: "character varying(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "destination_city",
                table: "trip",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<double>(
                name: "destination_latitude",
                table: "trip",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "destination_longitude",
                table: "trip",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<string>(
                name: "origin_address",
                table: "trip",
                type: "character varying(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "origin_city",
                table: "trip",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<double>(
                name: "origin_latitude",
                table: "trip",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "origin_longitude",
                table: "trip",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<int>(
                name: "pickup_radius_in_meters",
                table: "trip",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }
    }
}
