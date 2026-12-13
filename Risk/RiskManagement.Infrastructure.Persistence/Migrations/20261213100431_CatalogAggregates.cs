using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RiskManagement.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class CatalogAggregates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "Created",
                table: "RiskType",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedBy",
                table: "RiskType",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "Guid",
                table: "RiskType",
                type: "uniqueidentifier",
                nullable: false,
                defaultValueSql: "NEWID()");

            migrationBuilder.AddColumn<int>(
                name: "IsActive",
                table: "RiskType",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "IsLocked",
                table: "RiskType",
                type: "int",
                nullable: false,
                defaultValue: 3);

            migrationBuilder.AddColumn<bool>(
                name: "IsRemoved",
                table: "RiskType",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModified",
                table: "RiskType",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "LastModifiedBy",
                table: "RiskType",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Created",
                table: "Probability",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedBy",
                table: "Probability",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "Guid",
                table: "Probability",
                type: "uniqueidentifier",
                nullable: false,
                defaultValueSql: "NEWID()");

            migrationBuilder.AddColumn<int>(
                name: "IsActive",
                table: "Probability",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "IsLocked",
                table: "Probability",
                type: "int",
                nullable: false,
                defaultValue: 3);

            migrationBuilder.AddColumn<bool>(
                name: "IsRemoved",
                table: "Probability",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModified",
                table: "Probability",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "LastModifiedBy",
                table: "Probability",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Created",
                table: "Consequence",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedBy",
                table: "Consequence",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "Guid",
                table: "Consequence",
                type: "uniqueidentifier",
                nullable: false,
                defaultValueSql: "NEWID()");

            migrationBuilder.AddColumn<int>(
                name: "IsActive",
                table: "Consequence",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "IsLocked",
                table: "Consequence",
                type: "int",
                nullable: false,
                defaultValue: 3);

            migrationBuilder.AddColumn<bool>(
                name: "IsRemoved",
                table: "Consequence",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModified",
                table: "Consequence",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "LastModifiedBy",
                table: "Consequence",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "OperationLog",
                columns: table => new
                {
                    Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserFullname = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Username = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CompanyTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OrganizationChartTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Url = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DocumentType = table.Column<int>(type: "int", nullable: true),
                    DocumentGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Operation = table.Column<int>(type: "int", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IpAddress = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Message = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Body = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OperationLog", x => x.Guid);
                });

            migrationBuilder.CreateIndex(
                name: "IX_RiskType_Guid",
                table: "RiskType",
                column: "Guid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Probability_Guid",
                table: "Probability",
                column: "Guid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Consequence_Guid",
                table: "Consequence",
                column: "Guid",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OperationLog");

            migrationBuilder.DropIndex(
                name: "IX_RiskType_Guid",
                table: "RiskType");

            migrationBuilder.DropIndex(
                name: "IX_Probability_Guid",
                table: "Probability");

            migrationBuilder.DropIndex(
                name: "IX_Consequence_Guid",
                table: "Consequence");

            migrationBuilder.DropColumn(
                name: "Created",
                table: "RiskType");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "RiskType");

            migrationBuilder.DropColumn(
                name: "Guid",
                table: "RiskType");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "RiskType");

            migrationBuilder.DropColumn(
                name: "IsLocked",
                table: "RiskType");

            migrationBuilder.DropColumn(
                name: "IsRemoved",
                table: "RiskType");

            migrationBuilder.DropColumn(
                name: "LastModified",
                table: "RiskType");

            migrationBuilder.DropColumn(
                name: "LastModifiedBy",
                table: "RiskType");

            migrationBuilder.DropColumn(
                name: "Created",
                table: "Probability");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "Probability");

            migrationBuilder.DropColumn(
                name: "Guid",
                table: "Probability");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "Probability");

            migrationBuilder.DropColumn(
                name: "IsLocked",
                table: "Probability");

            migrationBuilder.DropColumn(
                name: "IsRemoved",
                table: "Probability");

            migrationBuilder.DropColumn(
                name: "LastModified",
                table: "Probability");

            migrationBuilder.DropColumn(
                name: "LastModifiedBy",
                table: "Probability");

            migrationBuilder.DropColumn(
                name: "Created",
                table: "Consequence");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "Consequence");

            migrationBuilder.DropColumn(
                name: "Guid",
                table: "Consequence");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "Consequence");

            migrationBuilder.DropColumn(
                name: "IsLocked",
                table: "Consequence");

            migrationBuilder.DropColumn(
                name: "IsRemoved",
                table: "Consequence");

            migrationBuilder.DropColumn(
                name: "LastModified",
                table: "Consequence");

            migrationBuilder.DropColumn(
                name: "LastModifiedBy",
                table: "Consequence");
        }
    }
}
