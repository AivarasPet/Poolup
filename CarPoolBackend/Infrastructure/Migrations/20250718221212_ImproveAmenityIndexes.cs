using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Carpool.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ImproveAmenityIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameIndex(
                name: "ix_amenity_value_amenity_id",
                table: "amenity_value",
                newName: "idx_amenity_value_amenity_id");

            migrationBuilder.CreateIndex(
                name: "idx_amenity_value_unique",
                table: "amenity_value",
                columns: new[] { "amenity_id", "value" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "idx_amenity_value_unique",
                table: "amenity_value");

            migrationBuilder.RenameIndex(
                name: "idx_amenity_value_amenity_id",
                table: "amenity_value",
                newName: "ix_amenity_value_amenity_id");
        }
    }
}
