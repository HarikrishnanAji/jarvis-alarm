using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace JarvisAlarm.Data.Migrations
{
    /// <inheritdoc />
    public partial class init1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "App");

            migrationBuilder.EnsureSchema(
                name: "Security");

            migrationBuilder.CreateTable(
                name: "Users",
                schema: "Security",
                columns: table => new
                {
                    UserId = table.Column<short>(type: "smallint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Active = table.Column<bool>(type: "bit", nullable: false, computedColumnSql: "CASE WHEN [DD] IS NULL THEN CAST(1 AS BIT) ELSE CAST(0 AS BIT) END", stored: true),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsAdmin = table.Column<bool>(type: "bit", nullable: false),
                    Rv = table.Column<short>(type: "smallint", nullable: false),
                    Dc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Dd = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Lu = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.UserId);
                });

            migrationBuilder.CreateTable(
                name: "Alarms",
                schema: "App",
                columns: table => new
                {
                    AlarmId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Label = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FireAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    IsRecurring = table.Column<bool>(type: "bit", nullable: false),
                    CronExpr = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Active = table.Column<bool>(type: "bit", nullable: false, computedColumnSql: "CASE WHEN [DD] IS NULL THEN CAST(1 AS BIT) ELSE CAST(0 AS BIT) END", stored: true),
                    Dc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    Lu = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    Dd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    UserId = table.Column<short>(type: "smallint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Alarms", x => x.AlarmId);
                    table.ForeignKey(
                        name: "FK_Alarms_Users_UserId",
                        column: x => x.UserId,
                        principalSchema: "Security",
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Alarms_UserId",
                schema: "App",
                table: "Alarms",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Alarms",
                schema: "App");

            migrationBuilder.DropTable(
                name: "Users",
                schema: "Security");
        }
    }
}
