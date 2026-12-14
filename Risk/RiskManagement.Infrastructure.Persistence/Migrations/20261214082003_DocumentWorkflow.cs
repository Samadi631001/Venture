using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RiskManagement.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class DocumentWorkflow : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Decision",
                table: "Workflows",
                type: "nvarchar(24)",
                maxLength: 24,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "DocumentGuid",
                table: "Workflows",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DocumentKind",
                table: "Workflows",
                type: "nvarchar(40)",
                maxLength: 40,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Sequence",
                table: "Workflows",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Stage",
                table: "Workflows",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TargetPeriodId",
                table: "Workflows",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Workflows_DocumentKind_DocumentGuid_Sequence",
                table: "Workflows",
                columns: new[] { "DocumentKind", "DocumentGuid", "Sequence" },
                unique: true,
                filter: "[DocumentKind] IS NOT NULL AND [DocumentGuid] IS NOT NULL AND [Sequence] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Workflows_DocumentKind_DocumentGuid_Sequence",
                table: "Workflows");

            migrationBuilder.DropColumn(
                name: "Decision",
                table: "Workflows");

            migrationBuilder.DropColumn(
                name: "DocumentGuid",
                table: "Workflows");

            migrationBuilder.DropColumn(
                name: "DocumentKind",
                table: "Workflows");

            migrationBuilder.DropColumn(
                name: "Sequence",
                table: "Workflows");

            migrationBuilder.DropColumn(
                name: "Stage",
                table: "Workflows");

            migrationBuilder.DropColumn(
                name: "TargetPeriodId",
                table: "Workflows");
        }
    }
}
