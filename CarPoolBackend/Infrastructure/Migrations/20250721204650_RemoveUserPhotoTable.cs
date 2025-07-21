using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Carpool.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RemoveUserPhotoTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "user_photo");

            migrationBuilder.AddColumn<string>(
                name: "photo_url",
                table: "user_info",
                type: "character varying(255)",
                maxLength: 255,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "photo_url",
                table: "user_info");

            migrationBuilder.CreateTable(
                name: "user_photo",
                columns: table => new
                {
                    user_id = table.Column<int>(type: "integer", nullable: false),
                    photo = table.Column<byte[]>(type: "bytea", nullable: false),
                    upload_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_user_photo", x => x.user_id);
                    table.ForeignKey(
                        name: "fk_user_info_user_photo_user_photo_temp_id",
                        column: x => x.user_id,
                        principalTable: "user_info",
                        principalColumn: "user_id",
                        onDelete: ReferentialAction.Cascade);
                });
        }
    }
}
