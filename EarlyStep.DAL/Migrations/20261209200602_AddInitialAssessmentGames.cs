using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EarlyStep.DAL.Migrations
{
    /// <inheritdoc />
    public partial class AddInitialAssessmentGames : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "InitialAssessmentGameResults",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    InitialAssessmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CategoryId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    GameSlug = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Order = table.Column<int>(type: "int", nullable: false),
                    Score = table.Column<double>(type: "float", nullable: true),
                    CorrectCount = table.Column<int>(type: "int", nullable: true),
                    TotalCount = table.Column<int>(type: "int", nullable: true),
                    DurationSeconds = table.Column<int>(type: "int", nullable: true),
                    CompletedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InitialAssessmentGameResults", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InitialAssessmentGameResults_InitialAssessments_InitialAssessmentId",
                        column: x => x.InitialAssessmentId,
                        principalTable: "InitialAssessments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "InitialAssessmentSelectedGames",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    InitialAssessmentConfigId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    GameSlug = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Order = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InitialAssessmentSelectedGames", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InitialAssessmentSelectedGames_InitialAssessmentConfigs_InitialAssessmentConfigId",
                        column: x => x.InitialAssessmentConfigId,
                        principalTable: "InitialAssessmentConfigs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_InitialAssessmentGameResults_InitialAssessmentId_CategoryId_GameSlug",
                table: "InitialAssessmentGameResults",
                columns: new[] { "InitialAssessmentId", "CategoryId", "GameSlug" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_InitialAssessmentSelectedGames_InitialAssessmentConfigId_GameSlug",
                table: "InitialAssessmentSelectedGames",
                columns: new[] { "InitialAssessmentConfigId", "GameSlug" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "InitialAssessmentGameResults");

            migrationBuilder.DropTable(
                name: "InitialAssessmentSelectedGames");
        }
    }
}
