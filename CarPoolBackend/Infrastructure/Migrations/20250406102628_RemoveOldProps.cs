using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Carpool.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RemoveOldProps : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "baggage_allowed",
                table: "trip");

            migrationBuilder.DropColumn(
                name: "conversations_allowed",
                table: "trip");

            migrationBuilder.DropColumn(
                name: "gender_amenity",
                table: "trip");

            migrationBuilder.DropColumn(
                name: "is_music_played",
                table: "trip");

            migrationBuilder.DropColumn(
                name: "pets_allowed",
                table: "trip");

            migrationBuilder.DropColumn(
                name: "smoking_allowed",
                table: "trip");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "baggage_allowed",
                table: "trip",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "conversations_allowed",
                table: "trip",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "gender_amenity",
                table: "trip",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "is_music_played",
                table: "trip",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "pets_allowed",
                table: "trip",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "smoking_allowed",
                table: "trip",
                type: "boolean",
                nullable: false,
                defaultValue: false);
        }
    }
}
