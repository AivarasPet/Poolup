using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Carpool.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class MissingMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_trip_user_DriverId1",
                table: "trip");

            migrationBuilder.DropIndex(
                name: "IX_trip_DriverId1",
                table: "trip");

            migrationBuilder.DropColumn(
                name: "DriverId1",
                table: "trip");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DriverId1",
                table: "trip",
                type: "integer",
                nullable: true);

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
        }
    }
}
