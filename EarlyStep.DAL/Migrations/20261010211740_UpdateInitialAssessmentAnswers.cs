using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EarlyStep.DAL.Migrations
{
    /// <inheritdoc />
    public partial class UpdateInitialAssessmentAnswers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TrainingPlanQuestionAnswers_TrainingPlanActivities_TrainingPlanActivityId",
                table: "TrainingPlanQuestionAnswers");

            migrationBuilder.DropForeignKey(
                name: "FK_TrainingPlanQuestionAnswers_TrainingPlanActivities_TrainingPlanActivityId1",
                table: "TrainingPlanQuestionAnswers");

            migrationBuilder.DropIndex(
                name: "IX_TrainingPlanQuestionAnswers_TrainingPlanActivityId_QuestionId",
                table: "TrainingPlanQuestionAnswers");

            migrationBuilder.DropIndex(
                name: "IX_TrainingPlanQuestionAnswers_TrainingPlanActivityId1",
                table: "TrainingPlanQuestionAnswers");

            migrationBuilder.DropColumn(
                name: "TrainingPlanActivityId1",
                table: "TrainingPlanQuestionAnswers");

            migrationBuilder.DropColumn(
                name: "SelectedOptionId",
                table: "InitialAssessmentQuestionResults");

            migrationBuilder.AddColumn<string>(
                name: "SelectedOptionIdsJson",
                table: "InitialAssessmentQuestionResults",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_TrainingPlanQuestionAnswers_TrainingPlanActivityId",
                table: "TrainingPlanQuestionAnswers",
                column: "TrainingPlanActivityId");

            migrationBuilder.AddForeignKey(
                name: "FK_TrainingPlanQuestionAnswers_TrainingPlanActivities_TrainingPlanActivityId",
                table: "TrainingPlanQuestionAnswers",
                column: "TrainingPlanActivityId",
                principalTable: "TrainingPlanActivities",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TrainingPlanQuestionAnswers_TrainingPlanActivities_TrainingPlanActivityId",
                table: "TrainingPlanQuestionAnswers");

            migrationBuilder.DropIndex(
                name: "IX_TrainingPlanQuestionAnswers_TrainingPlanActivityId",
                table: "TrainingPlanQuestionAnswers");

            migrationBuilder.DropColumn(
                name: "SelectedOptionIdsJson",
                table: "InitialAssessmentQuestionResults");

            migrationBuilder.AddColumn<Guid>(
                name: "TrainingPlanActivityId1",
                table: "TrainingPlanQuestionAnswers",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "SelectedOptionId",
                table: "InitialAssessmentQuestionResults",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_TrainingPlanQuestionAnswers_TrainingPlanActivityId_QuestionId",
                table: "TrainingPlanQuestionAnswers",
                columns: new[] { "TrainingPlanActivityId", "QuestionId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TrainingPlanQuestionAnswers_TrainingPlanActivityId1",
                table: "TrainingPlanQuestionAnswers",
                column: "TrainingPlanActivityId1");

            migrationBuilder.AddForeignKey(
                name: "FK_TrainingPlanQuestionAnswers_TrainingPlanActivities_TrainingPlanActivityId",
                table: "TrainingPlanQuestionAnswers",
                column: "TrainingPlanActivityId",
                principalTable: "TrainingPlanActivities",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TrainingPlanQuestionAnswers_TrainingPlanActivities_TrainingPlanActivityId1",
                table: "TrainingPlanQuestionAnswers",
                column: "TrainingPlanActivityId1",
                principalTable: "TrainingPlanActivities",
                principalColumn: "Id");
        }
    }
}
