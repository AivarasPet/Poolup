using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Carpool.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UserReviews : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<long>(
                name: "message_id",
                table: "trip_reservation",
                type: "bigint",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uuid"
            );

            migrationBuilder.CreateTable(
                name: "user_review",
                columns: table => new
                {
                    id = table
                        .Column<int>(type: "integer", nullable: false)
                        .Annotation(
                            "Npgsql:ValueGenerationStrategy",
                            NpgsqlValueGenerationStrategy.IdentityByDefaultColumn
                        ),
                    user_id = table.Column<int>(type: "integer", nullable: false),
                    author_id = table.Column<int>(type: "integer", nullable: true),
                    content = table.Column<string>(
                        type: "character varying(500)",
                        maxLength: 500,
                        nullable: true
                    ),
                    stars = table.Column<byte>(type: "smallint", nullable: false),
                    is_driver_review = table.Column<bool>(type: "boolean", nullable: false),
                    is_auto_generated_review = table.Column<bool>(type: "boolean", nullable: false),
                    creation_date = table.Column<DateTime>(
                        type: "timestamp with time zone",
                        nullable: false
                    ),
                    trip_id = table.Column<int>(type: "integer", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_user_review", x => x.id);
                }
            );

            migrationBuilder.CreateIndex(
                name: "ix_user_reviews_user_id",
                table: "user_review",
                column: "user_id"
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "user_review");

            migrationBuilder.AlterColumn<Guid>(
                name: "message_id",
                table: "trip_reservation",
                type: "uuid",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "bigint"
            );
        }
    }
}
