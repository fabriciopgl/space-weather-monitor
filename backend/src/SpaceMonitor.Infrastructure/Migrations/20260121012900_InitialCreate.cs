using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SpaceMonitor.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "asteroids",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    neo_reference_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    estimated_diameter_min_km = table.Column<double>(type: "double precision", nullable: false),
                    estimated_diameter_max_km = table.Column<double>(type: "double precision", nullable: false),
                    is_potentially_hazardous = table.Column<bool>(type: "boolean", nullable: false),
                    is_sentry_object = table.Column<bool>(type: "boolean", nullable: false),
                    nasa_jpl_url = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_asteroids", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "astronomy_pictures",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    date = table.Column<DateOnly>(type: "date", nullable: false),
                    title = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    explanation = table.Column<string>(type: "text", nullable: false),
                    url = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    hd_url = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    media_type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    copyright = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_astronomy_pictures", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "coronal_mass_ejections",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    activity_id = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    start_time = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    source_location = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    active_region_num = table.Column<int>(type: "integer", nullable: true),
                    note = table.Column<string>(type: "text", nullable: true),
                    link = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    speed = table.Column<double>(type: "double precision", nullable: true),
                    half_angle = table.Column<double>(type: "double precision", nullable: true),
                    latitude = table.Column<double>(type: "double precision", nullable: true),
                    longitude = table.Column<double>(type: "double precision", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_coronal_mass_ejections", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "solar_flares",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    flare_id = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    begin_time = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    peak_time = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    end_time = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    class_type = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    source_location = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    active_region_num = table.Column<int>(type: "integer", nullable: true),
                    note = table.Column<string>(type: "text", nullable: true),
                    link = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_solar_flares", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "users",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    email = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    password_hash = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    display_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_users", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "close_approaches",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    asteroid_id = table.Column<Guid>(type: "uuid", nullable: false),
                    close_approach_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    relative_velocity_km_per_second = table.Column<double>(type: "double precision", nullable: false),
                    relative_velocity_km_per_hour = table.Column<double>(type: "double precision", nullable: false),
                    miss_distance_km = table.Column<double>(type: "double precision", nullable: false),
                    miss_distance_lunar = table.Column<double>(type: "double precision", nullable: false),
                    orbiting_body = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_close_approaches", x => x.id);
                    table.ForeignKey(
                        name: "FK_close_approaches_asteroids_asteroid_id",
                        column: x => x.asteroid_id,
                        principalTable: "asteroids",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "saved_locations",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    latitude = table.Column<double>(type: "double precision", nullable: false),
                    longitude = table.Column<double>(type: "double precision", nullable: false),
                    altitude = table.Column<double>(type: "double precision", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_saved_locations", x => x.id);
                    table.ForeignKey(
                        name: "FK_saved_locations_users_user_id",
                        column: x => x.user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_asteroids_is_potentially_hazardous",
                table: "asteroids",
                column: "is_potentially_hazardous");

            migrationBuilder.CreateIndex(
                name: "IX_asteroids_neo_reference_id",
                table: "asteroids",
                column: "neo_reference_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_astronomy_pictures_date",
                table: "astronomy_pictures",
                column: "date",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_close_approaches_asteroid_id_close_approach_date",
                table: "close_approaches",
                columns: new[] { "asteroid_id", "close_approach_date" });

            migrationBuilder.CreateIndex(
                name: "IX_close_approaches_close_approach_date",
                table: "close_approaches",
                column: "close_approach_date");

            migrationBuilder.CreateIndex(
                name: "IX_coronal_mass_ejections_activity_id",
                table: "coronal_mass_ejections",
                column: "activity_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_coronal_mass_ejections_start_time",
                table: "coronal_mass_ejections",
                column: "start_time");

            migrationBuilder.CreateIndex(
                name: "IX_saved_locations_user_id",
                table: "saved_locations",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "IX_solar_flares_begin_time",
                table: "solar_flares",
                column: "begin_time");

            migrationBuilder.CreateIndex(
                name: "IX_solar_flares_class_type",
                table: "solar_flares",
                column: "class_type");

            migrationBuilder.CreateIndex(
                name: "IX_solar_flares_flare_id",
                table: "solar_flares",
                column: "flare_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_users_email",
                table: "users",
                column: "email",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "astronomy_pictures");

            migrationBuilder.DropTable(
                name: "close_approaches");

            migrationBuilder.DropTable(
                name: "coronal_mass_ejections");

            migrationBuilder.DropTable(
                name: "saved_locations");

            migrationBuilder.DropTable(
                name: "solar_flares");

            migrationBuilder.DropTable(
                name: "asteroids");

            migrationBuilder.DropTable(
                name: "users");
        }
    }
}
