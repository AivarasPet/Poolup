using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Carpool.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpdateArchivedTripAmenityToEnum : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_active_trip_amenity_amenity_value_amenity_value_id",
                table: "active_trip_amenity");

            migrationBuilder.DropForeignKey(
                name: "fk_archived_trip_amenity_amenity_value_amenity_value_id",
                table: "archived_trip_amenity");

            migrationBuilder.DropTable(
                name: "amenity_value");

            migrationBuilder.DropTable(
                name: "amenity");

            migrationBuilder.DropPrimaryKey(
                name: "PK_archived_trip_amenity",
                table: "archived_trip_amenity");

            migrationBuilder.DropIndex(
                name: "ix_archived_trip_amenity_amenity_value_id",
                table: "archived_trip_amenity");

            migrationBuilder.DropPrimaryKey(
                name: "PK_active_trip_amenity",
                table: "active_trip_amenity");

            migrationBuilder.DropIndex(
                name: "ix_active_trip_amenity_amenity_value_id",
                table: "active_trip_amenity");

            migrationBuilder.DropColumn(
                name: "amenity_value_id",
                table: "archived_trip_amenity");

            migrationBuilder.DropColumn(
                name: "amenity_value_id",
                table: "active_trip_amenity");

            migrationBuilder.AlterColumn<int>(
                name: "color",
                table: "car",
                type: "integer",
                nullable: false,
                oldClrType: typeof(byte),
                oldType: "smallint");

            migrationBuilder.AddColumn<byte>(
                name: "amenity",
                table: "archived_trip_amenity",
                type: "smallint",
                nullable: false,
                defaultValue: (byte)0);

            migrationBuilder.AddColumn<byte>(
                name: "amenity",
                table: "active_trip_amenity",
                type: "smallint",
                nullable: false,
                defaultValue: (byte)0);

            migrationBuilder.AddPrimaryKey(
                name: "PK_archived_trip_amenity",
                table: "archived_trip_amenity",
                columns: new[] { "trip_id", "amenity" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_active_trip_amenity",
                table: "active_trip_amenity",
                columns: new[] { "trip_id", "amenity" });

            migrationBuilder.CreateIndex(
                name: "IX_archived_trip_amenity_amenity",
                table: "archived_trip_amenity",
                column: "amenity");

            migrationBuilder.CreateIndex(
                name: "IX_active_trip_amenity_amenity",
                table: "active_trip_amenity",
                column: "amenity");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_archived_trip_amenity",
                table: "archived_trip_amenity");

            migrationBuilder.DropIndex(
                name: "IX_archived_trip_amenity_amenity",
                table: "archived_trip_amenity");

            migrationBuilder.DropPrimaryKey(
                name: "PK_active_trip_amenity",
                table: "active_trip_amenity");

            migrationBuilder.DropIndex(
                name: "IX_active_trip_amenity_amenity",
                table: "active_trip_amenity");

            migrationBuilder.DropColumn(
                name: "amenity",
                table: "archived_trip_amenity");

            migrationBuilder.DropColumn(
                name: "amenity",
                table: "active_trip_amenity");

            migrationBuilder.AlterColumn<byte>(
                name: "color",
                table: "car",
                type: "smallint",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AddColumn<int>(
                name: "amenity_value_id",
                table: "archived_trip_amenity",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "amenity_value_id",
                table: "active_trip_amenity",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddPrimaryKey(
                name: "PK_archived_trip_amenity",
                table: "archived_trip_amenity",
                columns: new[] { "trip_id", "amenity_value_id" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_active_trip_amenity",
                table: "active_trip_amenity",
                columns: new[] { "trip_id", "amenity_value_id" });

            migrationBuilder.CreateTable(
                name: "amenity",
                columns: table => new
                {
                    id = table.Column<byte>(type: "smallint", nullable: false),
                    is_boolean = table.Column<bool>(type: "boolean", nullable: false),
                    name = table.Column<string>(type: "character varying(100)", unicode: false, maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_amenity", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "amenity_value",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    amenity_id = table.Column<byte>(type: "smallint", nullable: false),
                    name = table.Column<string>(type: "character varying(50)", unicode: false, maxLength: 50, nullable: false),
                    value = table.Column<byte>(type: "smallint", nullable: false)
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

            migrationBuilder.CreateIndex(
                name: "ix_archived_trip_amenity_amenity_value_id",
                table: "archived_trip_amenity",
                column: "amenity_value_id");

            migrationBuilder.CreateIndex(
                name: "ix_active_trip_amenity_amenity_value_id",
                table: "active_trip_amenity",
                column: "amenity_value_id");

            migrationBuilder.CreateIndex(
                name: "idx_amenity_value_amenity_id",
                table: "amenity_value",
                column: "amenity_id");

            migrationBuilder.CreateIndex(
                name: "idx_amenity_value_unique",
                table: "amenity_value",
                columns: new[] { "amenity_id", "value" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "fk_active_trip_amenity_amenity_value_amenity_value_id",
                table: "active_trip_amenity",
                column: "amenity_value_id",
                principalTable: "amenity_value",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fk_archived_trip_amenity_amenity_value_amenity_value_id",
                table: "archived_trip_amenity",
                column: "amenity_value_id",
                principalTable: "amenity_value",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
