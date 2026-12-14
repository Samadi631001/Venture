using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RiskManagement.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class ControlTargets : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "EnvironmentalAssessmentDetailId",
                table: "VentureControls",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "JobHazardId",
                table: "VentureControls",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_VentureControls_PositionGuid_EnvironmentalAssessmentDetailId",
                table: "VentureControls",
                columns: new[] { "PositionGuid", "EnvironmentalAssessmentDetailId" });

            migrationBuilder.CreateIndex(
                name: "IX_VentureControls_PositionGuid_JobHazardId",
                table: "VentureControls",
                columns: new[] { "PositionGuid", "JobHazardId" });

            migrationBuilder.AddForeignKey(
                name: "FK_VentureControls_EnvironmentalAssessmentDetails_PositionGuid_EnvironmentalAssessmentDetailId",
                table: "VentureControls",
                columns: new[] { "PositionGuid", "EnvironmentalAssessmentDetailId" },
                principalTable: "EnvironmentalAssessmentDetails",
                principalColumns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_VentureControls_JobHazards_PositionGuid_JobHazardId",
                table: "VentureControls",
                columns: new[] { "PositionGuid", "JobHazardId" },
                principalTable: "JobHazards",
                principalColumns: new[] { "PositionGuid", "Id" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_VentureControls_EnvironmentalAssessmentDetails_PositionGuid_EnvironmentalAssessmentDetailId",
                table: "VentureControls");

            migrationBuilder.DropForeignKey(
                name: "FK_VentureControls_JobHazards_PositionGuid_JobHazardId",
                table: "VentureControls");

            migrationBuilder.DropIndex(
                name: "IX_VentureControls_PositionGuid_EnvironmentalAssessmentDetailId",
                table: "VentureControls");

            migrationBuilder.DropIndex(
                name: "IX_VentureControls_PositionGuid_JobHazardId",
                table: "VentureControls");

            migrationBuilder.DropColumn(
                name: "EnvironmentalAssessmentDetailId",
                table: "VentureControls");

            migrationBuilder.DropColumn(
                name: "JobHazardId",
                table: "VentureControls");
        }
    }
}
