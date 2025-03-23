using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Carpool.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class TripEntityRefactored : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_trip_location_departure_location_id",
                table: "trip");

            migrationBuilder.DropForeignKey(
                name: "fk_trip_location_destination_location_id",
                table: "trip");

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

            migrationBuilder.AlterColumn<int>(
                name: "id",
                table: "location",
                type: "integer",
                nullable: false,
                oldClrType: typeof(short),
                oldType: "smallint")
                .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn)
                .OldAnnotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);

            migrationBuilder.CreateTable(
                name: "amenity",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "character varying(100)", unicode: false, maxLength: 100, nullable: false),
                    is_boolean = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_amenity", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "trip_location",
                columns: table => new
                {
                    trip_id = table.Column<int>(type: "integer", nullable: false),
                    location_id = table.Column<int>(type: "integer", nullable: false)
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
                name: "amenity_value",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    amenity_id = table.Column<int>(type: "integer", nullable: false),
                    value = table.Column<byte>(type: "smallint", nullable: false),
                    name = table.Column<string>(type: "character varying(50)", unicode: false, maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_amenity_value", x => x.id);
                    table.ForeignKey(
                        name: "fk_amenity_value_amenity_amenity_id",
                        column: x => x.amenity_id,
                        principalTable: "amenity",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "trip_amenity",
                columns: table => new
                {
                    trip_id = table.Column<int>(type: "integer", nullable: false),
                    amenity_id = table.Column<int>(type: "integer", nullable: false),
                    value = table.Column<byte>(type: "smallint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_trip_amenity", x => new { x.trip_id, x.amenity_id });
                    table.ForeignKey(
                        name: "fk_trip_amenity__trip_trip_id",
                        column: x => x.trip_id,
                        principalTable: "trip",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_trip_amenity_amenity_amenity_id",
                        column: x => x.amenity_id,
                        principalTable: "amenity",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_amenity_value_amenity_id",
                table: "amenity_value",
                column: "amenity_id");

            migrationBuilder.CreateIndex(
                name: "ix_trip_amenity_amenity_id",
                table: "trip_amenity",
                column: "amenity_id");

            migrationBuilder.CreateIndex(
                name: "ix_trip_location_location_id",
                table: "trip_location",
                column: "location_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "amenity_value");

            migrationBuilder.DropTable(
                name: "trip_amenity");

            migrationBuilder.DropTable(
                name: "trip_location");

            migrationBuilder.DropTable(
                name: "amenity");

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

            migrationBuilder.AlterColumn<short>(
                name: "id",
                table: "location",
                type: "smallint",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer")
                .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn)
                .OldAnnotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);

            migrationBuilder.CreateIndex(
                name: "ix_trip_departure_location_id",
                table: "trip",
                column: "departure_location_id");

            migrationBuilder.CreateIndex(
                name: "ix_trip_destination_location_id",
                table: "trip",
                column: "destination_location_id");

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
    }
}
