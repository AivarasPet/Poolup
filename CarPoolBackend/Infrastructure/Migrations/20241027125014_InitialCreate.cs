using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Carpool.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "conversation",
                columns: table => new
                {
                    id = table
                        .Column<int>(type: "integer", nullable: false)
                        .Annotation(
                            "Npgsql:ValueGenerationStrategy",
                            NpgsqlValueGenerationStrategy.IdentityByDefaultColumn
                        ),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_conversation", x => x.id);
                }
            );

            migrationBuilder.CreateTable(
                name: "conversation_participant",
                columns: table => new
                {
                    id = table
                        .Column<int>(type: "integer", nullable: false)
                        .Annotation(
                            "Npgsql:ValueGenerationStrategy",
                            NpgsqlValueGenerationStrategy.IdentityByDefaultColumn
                        ),
                    conversation_id = table.Column<int>(type: "integer", nullable: false),
                    user_id = table.Column<int>(type: "integer", nullable: false),
                    last_read_message_id = table.Column<long>(type: "bigint", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_conversation_participant", x => x.id);
                }
            );

            migrationBuilder.CreateTable(
                name: "message",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false),
                    conversation_id = table.Column<int>(type: "integer", nullable: false),
                    timestamp = table.Column<DateTime>(
                        type: "timestamp with time zone",
                        nullable: false
                    ),
                    sender_id = table.Column<int>(type: "integer", nullable: false),
                    message_type = table.Column<byte>(type: "smallint", nullable: false),
                    content = table.Column<string>(
                        type: "character varying(1000)",
                        maxLength: 1000,
                        nullable: true
                    ),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_message", x => x.id);
                }
            );

            migrationBuilder.CreateTable(
                name: "trip_reservation",
                columns: table => new
                {
                    id = table
                        .Column<int>(type: "integer", nullable: false)
                        .Annotation(
                            "Npgsql:ValueGenerationStrategy",
                            NpgsqlValueGenerationStrategy.IdentityByDefaultColumn
                        ),
                    trip_id = table.Column<int>(type: "integer", nullable: false),
                    driver_id = table.Column<int>(type: "integer", nullable: false),
                    user_id = table.Column<int>(type: "integer", nullable: false),
                    seats = table.Column<int>(type: "integer", nullable: false),
                    reservation_date = table.Column<DateTime>(
                        type: "timestamp with time zone",
                        nullable: false
                    ),
                    status = table.Column<byte>(type: "smallint", nullable: false),
                    origin_city = table.Column<string>(
                        type: "character varying(100)",
                        maxLength: 100,
                        nullable: false
                    ),
                    destination_city = table.Column<string>(
                        type: "character varying(100)",
                        maxLength: 100,
                        nullable: false
                    ),
                    will_pick_up_user = table.Column<bool>(
                        type: "boolean",
                        nullable: false,
                        defaultValue: false
                    ),
                    will_drop_off_user = table.Column<bool>(
                        type: "boolean",
                        nullable: false,
                        defaultValue: false
                    ),
                    user_origin_address = table.Column<string>(
                        type: "character varying(255)",
                        maxLength: 255,
                        nullable: false
                    ),
                    user_origin_latitude = table.Column<double>(
                        type: "double precision",
                        nullable: false
                    ),
                    user_origin_longitude = table.Column<double>(
                        type: "double precision",
                        nullable: false
                    ),
                    user_destination_address = table.Column<string>(
                        type: "character varying(255)",
                        maxLength: 255,
                        nullable: false
                    ),
                    user_destination_latitude = table.Column<double>(
                        type: "double precision",
                        nullable: false
                    ),
                    user_destination_longitude = table.Column<double>(
                        type: "double precision",
                        nullable: false
                    ),
                    message_id = table.Column<Guid>(type: "uuid", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_trip_reservation", x => x.id);
                }
            );

            migrationBuilder.CreateTable(
                name: "user",
                columns: table => new
                {
                    id = table
                        .Column<int>(type: "integer", nullable: false)
                        .Annotation(
                            "Npgsql:ValueGenerationStrategy",
                            NpgsqlValueGenerationStrategy.IdentityByDefaultColumn
                        ),
                    username = table.Column<string>(
                        type: "character varying(100)",
                        maxLength: 100,
                        nullable: false
                    ),
                    password = table.Column<string>(
                        type: "character varying(100)",
                        maxLength: 100,
                        nullable: false
                    ),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_user", x => x.id);
                }
            );

            migrationBuilder.CreateTable(
                name: "car",
                columns: table => new
                {
                    id = table
                        .Column<int>(type: "integer", nullable: false)
                        .Annotation(
                            "Npgsql:ValueGenerationStrategy",
                            NpgsqlValueGenerationStrategy.IdentityByDefaultColumn
                        ),
                    maker = table.Column<string>(
                        type: "character varying(100)",
                        maxLength: 100,
                        nullable: false
                    ),
                    model = table.Column<string>(
                        type: "character varying(100)",
                        maxLength: 100,
                        nullable: false
                    ),
                    year = table.Column<int>(type: "integer", nullable: false),
                    user_id = table.Column<int>(type: "integer", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_car", x => x.id);
                    table.ForeignKey(
                        name: "FK_car_user_user_id",
                        column: x => x.user_id,
                        principalTable: "user",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "trip",
                columns: table => new
                {
                    id = table
                        .Column<int>(type: "integer", nullable: false)
                        .Annotation(
                            "Npgsql:ValueGenerationStrategy",
                            NpgsqlValueGenerationStrategy.IdentityByDefaultColumn
                        ),
                    driver_id = table.Column<int>(type: "integer", nullable: false),
                    creation_date = table.Column<DateTime>(
                        type: "timestamp with time zone",
                        nullable: false
                    ),
                    origin_city = table.Column<string>(
                        type: "character varying(100)",
                        maxLength: 100,
                        nullable: false
                    ),
                    destination_city = table.Column<string>(
                        type: "character varying(100)",
                        maxLength: 100,
                        nullable: false
                    ),
                    origin_address = table.Column<string>(
                        type: "character varying(255)",
                        maxLength: 255,
                        nullable: true
                    ),
                    origin_latitude = table.Column<double>(
                        type: "double precision",
                        nullable: false
                    ),
                    origin_longitude = table.Column<double>(
                        type: "double precision",
                        nullable: false
                    ),
                    destination_address = table.Column<string>(
                        type: "character varying(255)",
                        maxLength: 255,
                        nullable: true
                    ),
                    destination_latitude = table.Column<double>(
                        type: "double precision",
                        nullable: false
                    ),
                    destination_longitude = table.Column<double>(
                        type: "double precision",
                        nullable: false
                    ),
                    departure_date = table.Column<DateTime>(
                        type: "timestamp with time zone",
                        nullable: false
                    ),
                    price = table.Column<double>(type: "double precision", nullable: false),
                    car_id = table.Column<int>(type: "integer", nullable: true),
                    total_seats = table.Column<int>(type: "integer", nullable: false),
                    taken_seats = table.Column<int>(type: "integer", nullable: false),
                    pickup_radius_in_meters = table.Column<int>(type: "integer", nullable: false),
                    description = table.Column<string>(
                        type: "character varying(500)",
                        maxLength: 500,
                        nullable: true
                    ),
                    status = table.Column<byte>(type: "smallint", nullable: false),
                    gender_amenity = table.Column<int>(type: "integer", nullable: false),
                    pets_allowed = table.Column<bool>(type: "boolean", nullable: false),
                    is_music_played = table.Column<bool>(type: "boolean", nullable: false),
                    baggage_allowed = table.Column<bool>(type: "boolean", nullable: false),
                    smoking_allowed = table.Column<bool>(type: "boolean", nullable: false),
                    conversations_allowed = table.Column<bool>(type: "boolean", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_trip", x => x.id);
                    table.ForeignKey(
                        name: "FK_trip_car_car_id",
                        column: x => x.car_id,
                        principalTable: "car",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull
                    );
                    table.ForeignKey(
                        name: "FK_trip_user_driver_id",
                        column: x => x.driver_id,
                        principalTable: "user",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict
                    );
                }
            );

            migrationBuilder.CreateIndex(name: "IX_car_user_id", table: "car", column: "user_id");

            migrationBuilder.CreateIndex(name: "IX_trip_car_id", table: "trip", column: "car_id");

            migrationBuilder.CreateIndex(
                name: "IX_trip_driver_id",
                table: "trip",
                column: "driver_id"
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "conversation");

            migrationBuilder.DropTable(name: "conversation_participant");

            migrationBuilder.DropTable(name: "message");

            migrationBuilder.DropTable(name: "trip");

            migrationBuilder.DropTable(name: "trip_reservation");

            migrationBuilder.DropTable(name: "car");

            migrationBuilder.DropTable(name: "user");
        }
    }
}
