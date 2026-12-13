using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RiskManagement.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialRisk : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Consequence",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PositionGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Revision = table.Column<long>(type: "bigint", nullable: false),
                    LegacyId = table.Column<int>(type: "int", nullable: true),
                    HasLegacyReferences = table.Column<bool>(type: "bit", nullable: false),
                    Number = table.Column<int>(type: "int", nullable: false),
                    LatinDesc = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Comment = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Consequence", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Probability",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PositionGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Revision = table.Column<long>(type: "bigint", nullable: false),
                    LegacyId = table.Column<int>(type: "int", nullable: true),
                    HasLegacyReferences = table.Column<bool>(type: "bit", nullable: false),
                    Abbreviation = table.Column<string>(type: "nvarchar(1)", maxLength: 1, nullable: false),
                    LatinDesc = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Comment = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Probability", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RiskType",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PositionGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    Revision = table.Column<long>(type: "bigint", nullable: false),
                    LegacyId = table.Column<int>(type: "int", nullable: true),
                    HasLegacyReferences = table.Column<bool>(type: "bit", nullable: false),
                    UnitGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RiskType", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Consequence_PositionGuid_LegacyId",
                table: "Consequence",
                columns: new[] { "PositionGuid", "LegacyId" },
                unique: true,
                filter: "[LegacyId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Consequence_PositionGuid_Title",
                table: "Consequence",
                columns: new[] { "PositionGuid", "Title" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Probability_PositionGuid_Abbreviation",
                table: "Probability",
                columns: new[] { "PositionGuid", "Abbreviation" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Probability_PositionGuid_LegacyId",
                table: "Probability",
                columns: new[] { "PositionGuid", "LegacyId" },
                unique: true,
                filter: "[LegacyId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_RiskType_PositionGuid_LegacyId",
                table: "RiskType",
                columns: new[] { "PositionGuid", "LegacyId" },
                unique: true,
                filter: "[LegacyId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_RiskType_PositionGuid_Title",
                table: "RiskType",
                columns: new[] { "PositionGuid", "Title" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Consequence");

            migrationBuilder.DropTable(
                name: "Probability");

            migrationBuilder.DropTable(
                name: "RiskType");
        }
    }
}
