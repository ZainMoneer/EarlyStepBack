using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EarlyStep.DAL.Migrations
{
    /// <inheritdoc />
    public partial class AddPlanGameAnswers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DurationSeconds",
                table: "TrainingPlanActivities",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GameAnswersJson",
                table: "TrainingPlanActivities",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DurationSeconds",
                table: "TrainingPlanActivities");

            migrationBuilder.DropColumn(
                name: "GameAnswersJson",
                table: "TrainingPlanActivities");
        }
    }
}
