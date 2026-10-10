using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EarlyStep.DAL.Migrations
{
    /// <inheritdoc />
    public partial class EditTrainingPlanQuestionAnswer : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TrainingPlanQuestionAnswers_ActivityQuestions_QuestionId",
                table: "TrainingPlanQuestionAnswers");

            migrationBuilder.DropIndex(
                name: "IX_TrainingPlanQuestionAnswers_QuestionId",
                table: "TrainingPlanQuestionAnswers");

            migrationBuilder.DropIndex(
                name: "IX_TrainingPlanQuestionAnswers_TrainingPlanActivityId",
                table: "TrainingPlanQuestionAnswers");

            migrationBuilder.DropColumn(
                name: "Answer",
                table: "TrainingPlanQuestionAnswers");

            migrationBuilder.DropColumn(
                name: "ResponseTimeSeconds",
                table: "TrainingPlanQuestionAnswers");

            migrationBuilder.DropColumn(
                name: "PairKey",
                table: "QuestionOptions");

            migrationBuilder.AddColumn<string>(
                name: "SelectedOptionIdsJson",
                table: "TrainingPlanQuestionAnswers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<Guid>(
                name: "TrainingPlanActivityId1",
                table: "TrainingPlanQuestionAnswers",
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
                name: "FK_TrainingPlanQuestionAnswers_TrainingPlanActivities_TrainingPlanActivityId1",
                table: "TrainingPlanQuestionAnswers",
                column: "TrainingPlanActivityId1",
                principalTable: "TrainingPlanActivities",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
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
                name: "SelectedOptionIdsJson",
                table: "TrainingPlanQuestionAnswers");

            migrationBuilder.DropColumn(
                name: "TrainingPlanActivityId1",
                table: "TrainingPlanQuestionAnswers");

            migrationBuilder.AddColumn<string>(
                name: "Answer",
                table: "TrainingPlanQuestionAnswers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ResponseTimeSeconds",
                table: "TrainingPlanQuestionAnswers",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PairKey",
                table: "QuestionOptions",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_TrainingPlanQuestionAnswers_QuestionId",
                table: "TrainingPlanQuestionAnswers",
                column: "QuestionId");

            migrationBuilder.CreateIndex(
                name: "IX_TrainingPlanQuestionAnswers_TrainingPlanActivityId",
                table: "TrainingPlanQuestionAnswers",
                column: "TrainingPlanActivityId");

            migrationBuilder.AddForeignKey(
                name: "FK_TrainingPlanQuestionAnswers_ActivityQuestions_QuestionId",
                table: "TrainingPlanQuestionAnswers",
                column: "QuestionId",
                principalTable: "ActivityQuestions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
