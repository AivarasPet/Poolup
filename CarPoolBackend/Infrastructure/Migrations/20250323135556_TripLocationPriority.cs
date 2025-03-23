using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Carpool.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class TripLocationPriority : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_trip_amenity_amenity_amenity_id",
                table: "trip_amenity");

            migrationBuilder.DropColumn(
                name: "value",
                table: "trip_amenity");

            migrationBuilder.RenameColumn(
                name: "amenity_id",
                table: "trip_amenity",
                newName: "amenity_value_id");

            migrationBuilder.RenameIndex(
                name: "ix_trip_amenity_amenity_id",
                table: "trip_amenity",
                newName: "ix_trip_amenity_amenity_value_id");

            migrationBuilder.AddColumn<int>(
                name: "priority",
                table: "trip_location",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddForeignKey(
                name: "fk_trip_amenity_amenity_value_amenity_value_id",
                table: "trip_amenity",
                column: "amenity_value_id",
                principalTable: "amenity_value",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_trip_amenity_amenity_value_amenity_value_id",
                table: "trip_amenity");

            migrationBuilder.DropColumn(
                name: "priority",
                table: "trip_location");

            migrationBuilder.RenameColumn(
                name: "amenity_value_id",
                table: "trip_amenity",
                newName: "amenity_id");

            migrationBuilder.RenameIndex(
                name: "ix_trip_amenity_amenity_value_id",
                table: "trip_amenity",
                newName: "ix_trip_amenity_amenity_id");

            migrationBuilder.AddColumn<byte>(
                name: "value",
                table: "trip_amenity",
                type: "smallint",
                nullable: false,
                defaultValue: (byte)0);

            migrationBuilder.AddForeignKey(
                name: "fk_trip_amenity_amenity_amenity_id",
                table: "trip_amenity",
                column: "amenity_id",
                principalTable: "amenity",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
