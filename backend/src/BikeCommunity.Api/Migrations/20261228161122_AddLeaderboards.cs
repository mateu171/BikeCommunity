using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BikeCommunity.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddLeaderboards : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "LeaderboardPeriods",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Type = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    StartAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    EndAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LeaderboardPeriods", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "LeaderboardEntries",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    LeaderboardPeriodId = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<string>(type: "text", nullable: true),
                    ClubId = table.Column<Guid>(type: "uuid", nullable: true),
                    ClubName = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    TotalDistanceMeters = table.Column<double>(type: "double precision", nullable: false),
                    TotalElevationGainMeters = table.Column<double>(type: "double precision", nullable: false),
                    TotalActivities = table.Column<int>(type: "integer", nullable: false),
                    Rank = table.Column<int>(type: "integer", nullable: false),
                    CalculatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LeaderboardEntries", x => x.Id);
                    table.CheckConstraint("CK_LeaderboardEntries_ExactlyOneTarget", "(\"UserId\" IS NOT NULL AND \"ClubId\" IS NULL AND \"ClubName\" IS NULL) OR (\"UserId\" IS NULL AND \"ClubName\" IS NOT NULL)");
                    table.ForeignKey(
                        name: "FK_LeaderboardEntries_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LeaderboardEntries_Clubs_ClubId",
                        column: x => x.ClubId,
                        principalTable: "Clubs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_LeaderboardEntries_LeaderboardPeriods_LeaderboardPeriodId",
                        column: x => x.LeaderboardPeriodId,
                        principalTable: "LeaderboardPeriods",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_LeaderboardEntries_ClubId",
                table: "LeaderboardEntries",
                column: "ClubId");

            migrationBuilder.CreateIndex(
                name: "IX_LeaderboardEntries_LeaderboardPeriodId_ClubId",
                table: "LeaderboardEntries",
                columns: new[] { "LeaderboardPeriodId", "ClubId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_LeaderboardEntries_LeaderboardPeriodId_UserId",
                table: "LeaderboardEntries",
                columns: new[] { "LeaderboardPeriodId", "UserId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_LeaderboardEntries_Rank",
                table: "LeaderboardEntries",
                column: "Rank");

            migrationBuilder.CreateIndex(
                name: "IX_LeaderboardEntries_UserId",
                table: "LeaderboardEntries",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_LeaderboardPeriods_Type_StartAtUtc_EndAtUtc",
                table: "LeaderboardPeriods",
                columns: new[] { "Type", "StartAtUtc", "EndAtUtc" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LeaderboardEntries");

            migrationBuilder.DropTable(
                name: "LeaderboardPeriods");
        }
    }
}
