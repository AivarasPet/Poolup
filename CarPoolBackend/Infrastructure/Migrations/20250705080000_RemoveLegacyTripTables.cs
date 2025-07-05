using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Carpool.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RemoveLegacyTripTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Remove foreign key constraints first
            migrationBuilder.DropForeignKey(
                name: "fk_trip_reservation_trip_trip_id",
                table: "trip_reservation");

            migrationBuilder.DropForeignKey(
                name: "fk_trip_reservation_user_user_id",
                table: "trip_reservation");

            migrationBuilder.DropForeignKey(
                name: "fk_trip_amenity_amenity_value_amenity_value_id",
                table: "trip_amenity");

            migrationBuilder.DropForeignKey(
                name: "fk_trip_amenity_trip_trip_id",
                table: "trip_amenity");

            migrationBuilder.DropForeignKey(
                name: "fk_trip_location_location_location_id",
                table: "trip_location");

            migrationBuilder.DropForeignKey(
                name: "fk_trip_location_trip_trip_id",
                table: "trip_location");

            migrationBuilder.DropForeignKey(
                name: "fk_trip_car_car_id",
                table: "trip");

            migrationBuilder.DropForeignKey(
                name: "fk_trip_user_driver_id",
                table: "trip");

            // Drop all legacy trip tables
            migrationBuilder.DropTable(name: "trip_reservation");
            migrationBuilder.DropTable(name: "trip_amenity");
            migrationBuilder.DropTable(name: "trip_location");
            migrationBuilder.DropTable(name: "trip");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Recreation of legacy tables would be complex and is not necessary
            // since we're permanently migrating to the new structure
            throw new NotSupportedException("This migration cannot be reversed. The legacy trip tables have been permanently removed.");
        }
    }
}