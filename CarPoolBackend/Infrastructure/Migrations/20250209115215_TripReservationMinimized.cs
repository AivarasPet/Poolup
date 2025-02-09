using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Carpool.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class TripReservationMinimized : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_trip_user_driver_id",
                table: "trip");

            migrationBuilder.DropColumn(
                name: "destination_city",
                table: "trip_reservation");

            migrationBuilder.DropColumn(
                name: "driver_id",
                table: "trip_reservation");

            migrationBuilder.DropColumn(
                name: "origin_city",
                table: "trip_reservation");

            migrationBuilder.DropColumn(
                name: "user_destination_address",
                table: "trip_reservation");

            migrationBuilder.DropColumn(
                name: "user_destination_latitude",
                table: "trip_reservation");

            migrationBuilder.DropColumn(
                name: "user_destination_longitude",
                table: "trip_reservation");

            migrationBuilder.DropColumn(
                name: "user_origin_address",
                table: "trip_reservation");

            migrationBuilder.DropColumn(
                name: "user_origin_latitude",
                table: "trip_reservation");

            migrationBuilder.DropColumn(
                name: "user_origin_longitude",
                table: "trip_reservation");

            migrationBuilder.DropColumn(
                name: "will_drop_off_user",
                table: "trip_reservation");

            migrationBuilder.DropColumn(
                name: "will_pick_up_user",
                table: "trip_reservation");

            migrationBuilder.RenameIndex(
                name: "IX_trip_driver_id",
                table: "trip",
                newName: "ix_trip_driver_id");

            migrationBuilder.AddColumn<int>(
                name: "DriverId1",
                table: "trip",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "ix_trip_reservation_trip_id",
                table: "trip_reservation",
                column: "trip_id");

            migrationBuilder.CreateIndex(
                name: "IX_trip_DriverId1",
                table: "trip",
                column: "DriverId1");

            migrationBuilder.AddForeignKey(
                name: "FK_trip_user_DriverId1",
                table: "trip",
                column: "DriverId1",
                principalTable: "user",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "fk_trip__user_driver_id",
                table: "trip",
                column: "driver_id",
                principalTable: "user",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_trip_reservation__trip_trip_id",
                table: "trip_reservation",
                column: "trip_id",
                principalTable: "trip",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_trip_user_DriverId1",
                table: "trip");

            migrationBuilder.DropForeignKey(
                name: "fk_trip__user_driver_id",
                table: "trip");

            migrationBuilder.DropForeignKey(
                name: "fk_trip_reservation__trip_trip_id",
                table: "trip_reservation");

            migrationBuilder.DropIndex(
                name: "ix_trip_reservation_trip_id",
                table: "trip_reservation");

            migrationBuilder.DropIndex(
                name: "IX_trip_DriverId1",
                table: "trip");

            migrationBuilder.DropColumn(
                name: "DriverId1",
                table: "trip");

            migrationBuilder.RenameIndex(
                name: "ix_trip_driver_id",
                table: "trip",
                newName: "IX_trip_driver_id");

            migrationBuilder.AddColumn<string>(
                name: "destination_city",
                table: "trip_reservation",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "driver_id",
                table: "trip_reservation",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "origin_city",
                table: "trip_reservation",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "user_destination_address",
                table: "trip_reservation",
                type: "character varying(255)",
                maxLength: 255,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<double>(
                name: "user_destination_latitude",
                table: "trip_reservation",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "user_destination_longitude",
                table: "trip_reservation",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<string>(
                name: "user_origin_address",
                table: "trip_reservation",
                type: "character varying(255)",
                maxLength: 255,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<double>(
                name: "user_origin_latitude",
                table: "trip_reservation",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "user_origin_longitude",
                table: "trip_reservation",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<bool>(
                name: "will_drop_off_user",
                table: "trip_reservation",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "will_pick_up_user",
                table: "trip_reservation",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddForeignKey(
                name: "FK_trip_user_driver_id",
                table: "trip",
                column: "driver_id",
                principalTable: "user",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
