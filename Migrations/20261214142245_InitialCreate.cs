using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace SiemensPlcServer.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "plc_command",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    ts = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    request_id = table.Column<Guid>(type: "uuid", nullable: false),
                    tag = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    value = table.Column<string>(type: "jsonb", nullable: false),
                    plc_type = table.Column<string>(type: "text", nullable: true),
                    clr_type = table.Column<string>(type: "text", nullable: true),
                    pulse_ms = table.Column<int>(type: "integer", nullable: false),
                    ok = table.Column<bool>(type: "boolean", nullable: false),
                    error = table.Column<string>(type: "character varying(1024)", maxLength: 1024, nullable: true),
                    user_name = table.Column<string>(type: "text", nullable: true),
                    connection_id = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_plc_command", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "plc_event",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    ts = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    code = table.Column<int>(type: "integer", nullable: false),
                    name = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    is_on = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_plc_event", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "telemetry_1s",
                columns: table => new
                {
                    ts = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    channel = table.Column<short>(type: "smallint", nullable: false),
                    samples = table.Column<int>(type: "integer", nullable: false),
                    t_avg = table.Column<double>(type: "double precision", nullable: false),
                    t_min = table.Column<double>(type: "double precision", nullable: false),
                    t_max = table.Column<double>(type: "double precision", nullable: false),
                    temp_avg = table.Column<double>(type: "double precision", nullable: false),
                    i_avg = table.Column<double>(type: "double precision", nullable: false),
                    valid_ratio = table.Column<double>(type: "double precision", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_telemetry_1s", x => new { x.ts, x.channel });
                });

            migrationBuilder.CreateIndex(
                name: "IX_plc_command_tag_ts",
                table: "plc_command",
                columns: new[] { "tag", "ts" });

            migrationBuilder.CreateIndex(
                name: "IX_plc_command_ts",
                table: "plc_command",
                column: "ts");

            migrationBuilder.CreateIndex(
                name: "IX_plc_event_code_ts",
                table: "plc_event",
                columns: new[] { "code", "ts" });

            migrationBuilder.CreateIndex(
                name: "IX_plc_event_ts",
                table: "plc_event",
                column: "ts");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "plc_command");

            migrationBuilder.DropTable(
                name: "plc_event");

            migrationBuilder.DropTable(
                name: "telemetry_1s");
        }
    }
}
