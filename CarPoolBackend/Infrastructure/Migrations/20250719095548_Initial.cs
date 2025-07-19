using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Carpool.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "amenity",
                columns: table => new
                {
                    id = table.Column<byte>(type: "smallint", nullable: false),
                    name = table.Column<string>(type: "character varying(100)", unicode: false, maxLength: 100, nullable: false),
                    is_boolean = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_amenity", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "conversation",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_conversation", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "conversation_participant",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    conversation_id = table.Column<int>(type: "integer", nullable: false),
                    user_id = table.Column<int>(type: "integer", nullable: false),
                    last_read_message_id = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_conversation_participant", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "location",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    friendly_name = table.Column<string>(type: "character varying(50)", unicode: false, maxLength: 50, nullable: false),
                    latitude = table.Column<double>(type: "double precision", precision: 18, scale: 6, nullable: false),
                    longitude = table.Column<double>(type: "double precision", precision: 18, scale: 6, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_location", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "message",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false),
                    conversation_id = table.Column<int>(type: "integer", nullable: false),
                    timestamp = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    sender_id = table.Column<int>(type: "integer", nullable: false),
                    message_type = table.Column<byte>(type: "smallint", nullable: false),
                    content = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_message", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "user",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    phone_number = table.Column<string>(type: "character varying(20)", unicode: false, maxLength: 20, nullable: true),
                    email = table.Column<string>(type: "character varying(320)", unicode: false, maxLength: 320, nullable: true),
                    rating = table.Column<decimal>(type: "numeric(2,1)", nullable: false),
                    rating_count = table.Column<int>(type: "integer", nullable: false),
                    facebook_id = table.Column<string>(type: "character varying(250)", unicode: false, maxLength: 250, nullable: true),
                    device_token = table.Column<string>(type: "character varying(255)", unicode: false, maxLength: 255, nullable: true),
                    device_type = table.Column<string>(type: "character varying(20)", unicode: false, maxLength: 20, nullable: true),
                    device_token_updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_user", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "user_review",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    user_id = table.Column<int>(type: "integer", nullable: false),
                    author_id = table.Column<int>(type: "integer", nullable: true),
                    content = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    stars = table.Column<byte>(type: "smallint", nullable: false),
                    is_driver_review = table.Column<bool>(type: "boolean", nullable: false),
                    is_auto_generated_review = table.Column<bool>(type: "boolean", nullable: false),
                    creation_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    trip_id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_user_review", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "amenity_value",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    amenity_id = table.Column<byte>(type: "smallint", nullable: false),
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
                name: "car",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    license_number = table.Column<string>(type: "character varying(10)", unicode: false, maxLength: 10, nullable: false),
                    maker = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    model = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    year = table.Column<int>(type: "integer", nullable: false),
                    color = table.Column<byte>(type: "smallint", nullable: false),
                    user_id = table.Column<int>(type: "integer", nullable: false),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_car", x => x.id);
                    table.ForeignKey(
                        name: "FK_car_user_user_id",
                        column: x => x.user_id,
                        principalTable: "user",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "user_info",
                columns: table => new
                {
                    user_id = table.Column<int>(type: "integer", nullable: false),
                    first_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    last_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    profile_url = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    birth_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    user_confirmed_info = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_user_info", x => x.user_id);
                    table.ForeignKey(
                        name: "fk_user_info_user_user_id",
                        column: x => x.user_id,
                        principalTable: "user",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "active_trip",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    driver_id = table.Column<int>(type: "integer", nullable: false),
                    creation_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    departure_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    price = table.Column<double>(type: "double precision", nullable: false),
                    car_id = table.Column<int>(type: "integer", nullable: false),
                    total_seats = table.Column<int>(type: "integer", nullable: false),
                    taken_seats = table.Column<int>(type: "integer", nullable: false),
                    description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    status = table.Column<byte>(type: "smallint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_active_trip", x => x.id);
                    table.ForeignKey(
                        name: "fk_active_trip__user_driver_id",
                        column: x => x.driver_id,
                        principalTable: "user",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_active_trip_car_car_id",
                        column: x => x.car_id,
                        principalTable: "car",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "archived_trip",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    driver_id = table.Column<int>(type: "integer", nullable: false),
                    creation_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    departure_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    price = table.Column<double>(type: "double precision", nullable: false),
                    car_id = table.Column<int>(type: "integer", nullable: false),
                    total_seats = table.Column<int>(type: "integer", nullable: false),
                    taken_seats = table.Column<int>(type: "integer", nullable: false),
                    description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    status = table.Column<byte>(type: "smallint", nullable: false),
                    archived_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_archived_trip", x => x.id);
                    table.ForeignKey(
                        name: "fk_archived_trip__user_driver_id",
                        column: x => x.driver_id,
                        principalTable: "user",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_archived_trip_car_car_id",
                        column: x => x.car_id,
                        principalTable: "car",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                });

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

            migrationBuilder.CreateTable(
                name: "active_trip_amenity",
                columns: table => new
                {
                    trip_id = table.Column<int>(type: "integer", nullable: false),
                    amenity_value_id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_active_trip_amenity", x => new { x.trip_id, x.amenity_value_id });
                    table.ForeignKey(
                        name: "fk_active_trip_amenity__active_trip_trip_id",
                        column: x => x.trip_id,
                        principalTable: "active_trip",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_active_trip_amenity_amenity_value_amenity_value_id",
                        column: x => x.amenity_value_id,
                        principalTable: "amenity_value",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "active_trip_location",
                columns: table => new
                {
                    trip_id = table.Column<int>(type: "integer", nullable: false),
                    location_id = table.Column<int>(type: "integer", nullable: false),
                    priority = table.Column<byte>(type: "smallint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_active_trip_location", x => new { x.trip_id, x.location_id });
                    table.ForeignKey(
                        name: "fk_active_trip_location_active_trip_trip_id",
                        column: x => x.trip_id,
                        principalTable: "active_trip",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_active_trip_location_location_location_id",
                        column: x => x.location_id,
                        principalTable: "location",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "active_trip_reservation",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    trip_id = table.Column<int>(type: "integer", nullable: false),
                    user_id = table.Column<int>(type: "integer", nullable: false),
                    seats = table.Column<int>(type: "integer", nullable: false),
                    reservation_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    status = table.Column<byte>(type: "smallint", nullable: false),
                    message_id = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_active_trip_reservation", x => x.id);
                    table.ForeignKey(
                        name: "fk_active_trip_reservation__user_user_id",
                        column: x => x.user_id,
                        principalTable: "user",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_active_trip_reservation_active_trip_trip_id",
                        column: x => x.trip_id,
                        principalTable: "active_trip",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "archived_trip_amenity",
                columns: table => new
                {
                    trip_id = table.Column<int>(type: "integer", nullable: false),
                    amenity_value_id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_archived_trip_amenity", x => new { x.trip_id, x.amenity_value_id });
                    table.ForeignKey(
                        name: "fk_archived_trip_amenity__archived_trip_trip_id",
                        column: x => x.trip_id,
                        principalTable: "archived_trip",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_archived_trip_amenity_amenity_value_amenity_value_id",
                        column: x => x.amenity_value_id,
                        principalTable: "amenity_value",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "archived_trip_location",
                columns: table => new
                {
                    trip_id = table.Column<int>(type: "integer", nullable: false),
                    location_id = table.Column<int>(type: "integer", nullable: false),
                    priority = table.Column<byte>(type: "smallint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_archived_trip_location", x => new { x.trip_id, x.location_id });
                    table.ForeignKey(
                        name: "fk_archived_trip_location_archived_trip_trip_id",
                        column: x => x.trip_id,
                        principalTable: "archived_trip",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_archived_trip_location_location_location_id",
                        column: x => x.location_id,
                        principalTable: "location",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "archived_trip_reservation",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    trip_id = table.Column<int>(type: "integer", nullable: false),
                    user_id = table.Column<int>(type: "integer", nullable: false),
                    seats = table.Column<int>(type: "integer", nullable: false),
                    reservation_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    status = table.Column<byte>(type: "smallint", nullable: false),
                    message_id = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_archived_trip_reservation", x => x.id);
                    table.ForeignKey(
                        name: "fk_archived_trip_reservation__user_user_id",
                        column: x => x.user_id,
                        principalTable: "user",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_archived_trip_reservation_archived_trip_trip_id",
                        column: x => x.trip_id,
                        principalTable: "archived_trip",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_active_trip_car_id",
                table: "active_trip",
                column: "car_id");

            migrationBuilder.CreateIndex(
                name: "IX_active_trip_departure_date",
                table: "active_trip",
                column: "departure_date");

            migrationBuilder.CreateIndex(
                name: "IX_active_trip_departure_date_status",
                table: "active_trip",
                columns: new[] { "departure_date", "status" });

            migrationBuilder.CreateIndex(
                name: "ix_active_trip_driver_id",
                table: "active_trip",
                column: "driver_id");

            migrationBuilder.CreateIndex(
                name: "IX_active_trip_status",
                table: "active_trip",
                column: "status");

            migrationBuilder.CreateIndex(
                name: "ix_active_trip_amenity_amenity_value_id",
                table: "active_trip_amenity",
                column: "amenity_value_id");

            migrationBuilder.CreateIndex(
                name: "ix_active_trip_location_location_id",
                table: "active_trip_location",
                column: "location_id");

            migrationBuilder.CreateIndex(
                name: "ix_active_trip_reservation_trip_id",
                table: "active_trip_reservation",
                column: "trip_id");

            migrationBuilder.CreateIndex(
                name: "IX_active_trip_reservation_trip_id_user_id",
                table: "active_trip_reservation",
                columns: new[] { "trip_id", "user_id" });

            migrationBuilder.CreateIndex(
                name: "ix_active_trip_reservation_user_id",
                table: "active_trip_reservation",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "idx_amenity_value_amenity_id",
                table: "amenity_value",
                column: "amenity_id");

            migrationBuilder.CreateIndex(
                name: "idx_amenity_value_unique",
                table: "amenity_value",
                columns: new[] { "amenity_id", "value" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_archived_trip_archived_date",
                table: "archived_trip",
                column: "archived_date");

            migrationBuilder.CreateIndex(
                name: "ix_archived_trip_car_id",
                table: "archived_trip",
                column: "car_id");

            migrationBuilder.CreateIndex(
                name: "IX_archived_trip_departure_date",
                table: "archived_trip",
                column: "departure_date");

            migrationBuilder.CreateIndex(
                name: "ix_archived_trip_driver_id",
                table: "archived_trip",
                column: "driver_id");

            migrationBuilder.CreateIndex(
                name: "IX_archived_trip_driver_id_departure_date",
                table: "archived_trip",
                columns: new[] { "driver_id", "departure_date" });

            migrationBuilder.CreateIndex(
                name: "ix_archived_trip_amenity_amenity_value_id",
                table: "archived_trip_amenity",
                column: "amenity_value_id");

            migrationBuilder.CreateIndex(
                name: "ix_archived_trip_location_location_id",
                table: "archived_trip_location",
                column: "location_id");

            migrationBuilder.CreateIndex(
                name: "ix_archived_trip_reservation_trip_id",
                table: "archived_trip_reservation",
                column: "trip_id");

            migrationBuilder.CreateIndex(
                name: "IX_archived_trip_reservation_trip_id_user_id",
                table: "archived_trip_reservation",
                columns: new[] { "trip_id", "user_id" });

            migrationBuilder.CreateIndex(
                name: "ix_archived_trip_reservation_user_id",
                table: "archived_trip_reservation",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "IX_car_user_id",
                table: "car",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "idx_location_name_ci",
                table: "location",
                column: "name");

            migrationBuilder.CreateIndex(
                name: "IX_location_friendly_name",
                table: "location",
                column: "friendly_name");

            migrationBuilder.CreateIndex(
                name: "ix_user_reviews_user_id",
                table: "user_review",
                column: "user_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "active_trip_amenity");

            migrationBuilder.DropTable(
                name: "active_trip_location");

            migrationBuilder.DropTable(
                name: "active_trip_reservation");

            migrationBuilder.DropTable(
                name: "archived_trip_amenity");

            migrationBuilder.DropTable(
                name: "archived_trip_location");

            migrationBuilder.DropTable(
                name: "archived_trip_reservation");

            migrationBuilder.DropTable(
                name: "conversation");

            migrationBuilder.DropTable(
                name: "conversation_participant");

            migrationBuilder.DropTable(
                name: "message");

            migrationBuilder.DropTable(
                name: "user_photo");

            migrationBuilder.DropTable(
                name: "user_review");

            migrationBuilder.DropTable(
                name: "active_trip");

            migrationBuilder.DropTable(
                name: "amenity_value");

            migrationBuilder.DropTable(
                name: "location");

            migrationBuilder.DropTable(
                name: "archived_trip");

            migrationBuilder.DropTable(
                name: "user_info");

            migrationBuilder.DropTable(
                name: "amenity");

            migrationBuilder.DropTable(
                name: "car");

            migrationBuilder.DropTable(
                name: "user");
        }
    }
}
