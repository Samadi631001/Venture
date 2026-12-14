using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RiskManagement.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AlignAggregateAuditing : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {


            migrationBuilder.RenameColumn(
                name: "CreatedByUserGuid",
                table: "Ventures",
                newName: "CreatedBy");

            migrationBuilder.RenameColumn(
                name: "CreatedByUserGuid",
                table: "VenturePositiveFactors",
                newName: "CreatedBy");

            migrationBuilder.RenameColumn(
                name: "CreatedByUserGuid",
                table: "VentureMerges",
                newName: "CreatedBy");

            migrationBuilder.RenameColumn(
                name: "CreatedByUserGuid",
                table: "VentureControls",
                newName: "CreatedBy");

            migrationBuilder.RenameColumn(
                name: "CreatedByUserGuid",
                table: "VentureAnalyses",
                newName: "CreatedBy");

            migrationBuilder.RenameColumn(
                name: "CreatedByUserGuid",
                table: "RiskRecords",
                newName: "CreatedBy");

            migrationBuilder.RenameColumn(
                name: "CreatedByUserGuid",
                table: "RiskIdentifications",
                newName: "CreatedBy");

            migrationBuilder.RenameColumn(
                name: "CreatedByUserGuid",
                table: "RiskHeaders",
                newName: "CreatedBy");

            migrationBuilder.RenameColumn(
                name: "CreatedByUserGuid",
                table: "RiskConversions",
                newName: "CreatedBy");

            migrationBuilder.RenameColumn(
                name: "CreatedByUserGuid",
                table: "RiskAnalysisLogs",
                newName: "CreatedBy");

            migrationBuilder.RenameColumn(
                name: "CreatedByUserGuid",
                table: "RiskAnalyses",
                newName: "CreatedBy");

            migrationBuilder.RenameColumn(
                name: "CreatedByUserGuid",
                table: "JobHazards",
                newName: "CreatedBy");

            migrationBuilder.RenameColumn(
                name: "CreatedByUserGuid",
                table: "JobHazardFactors",
                newName: "CreatedBy");

            migrationBuilder.RenameColumn(
                name: "CreatedByUserGuid",
                table: "JobHazardAnalyses",
                newName: "CreatedBy");

            migrationBuilder.RenameColumn(
                name: "CreatedByUserGuid",
                table: "EnvironmentalAssessments",
                newName: "CreatedBy");

            migrationBuilder.RenameColumn(
                name: "CreatedByUserGuid",
                table: "ControlHeaders",
                newName: "CreatedBy");

            migrationBuilder.AddColumn<DateTime>(
                name: "Created",
                table: "Workflows",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedBy",
                table: "Workflows",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<int>(
                name: "IsActive",
                table: "Workflows",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "IsLocked",
                table: "Workflows",
                type: "int",
                nullable: false,
                defaultValue: 3);

            migrationBuilder.AddColumn<bool>(
                name: "IsRemoved",
                table: "Workflows",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModified",
                table: "Workflows",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "LastModifiedBy",
                table: "Workflows",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Created",
                table: "VentureStrategyImpacts",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedBy",
                table: "VentureStrategyImpacts",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<int>(
                name: "IsActive",
                table: "VentureStrategyImpacts",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "IsLocked",
                table: "VentureStrategyImpacts",
                type: "int",
                nullable: false,
                defaultValue: 3);

            migrationBuilder.AddColumn<bool>(
                name: "IsRemoved",
                table: "VentureStrategyImpacts",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModified",
                table: "VentureStrategyImpacts",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "LastModifiedBy",
                table: "VentureStrategyImpacts",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "CreatedBy",
                table: "Ventures",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Created",
                table: "Ventures",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "IsActive",
                table: "Ventures",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "IsLocked",
                table: "Ventures",
                type: "int",
                nullable: false,
                defaultValue: 3);

            migrationBuilder.AddColumn<bool>(
                name: "IsRemoved",
                table: "Ventures",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModified",
                table: "Ventures",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "LastModifiedBy",
                table: "Ventures",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Created",
                table: "VentureResponsibleUnits",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedBy",
                table: "VentureResponsibleUnits",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<int>(
                name: "IsActive",
                table: "VentureResponsibleUnits",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "IsLocked",
                table: "VentureResponsibleUnits",
                type: "int",
                nullable: false,
                defaultValue: 3);

            migrationBuilder.AddColumn<bool>(
                name: "IsRemoved",
                table: "VentureResponsibleUnits",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModified",
                table: "VentureResponsibleUnits",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "LastModifiedBy",
                table: "VentureResponsibleUnits",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Created",
                table: "VentureResponsibilities",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedBy",
                table: "VentureResponsibilities",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<int>(
                name: "IsActive",
                table: "VentureResponsibilities",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "IsLocked",
                table: "VentureResponsibilities",
                type: "int",
                nullable: false,
                defaultValue: 3);

            migrationBuilder.AddColumn<bool>(
                name: "IsRemoved",
                table: "VentureResponsibilities",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModified",
                table: "VentureResponsibilities",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "LastModifiedBy",
                table: "VentureResponsibilities",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Created",
                table: "VentureResponses",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedBy",
                table: "VentureResponses",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<int>(
                name: "IsActive",
                table: "VentureResponses",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "IsLocked",
                table: "VentureResponses",
                type: "int",
                nullable: false,
                defaultValue: 3);

            migrationBuilder.AddColumn<bool>(
                name: "IsRemoved",
                table: "VentureResponses",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModified",
                table: "VentureResponses",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "LastModifiedBy",
                table: "VentureResponses",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Created",
                table: "VentureRelations",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedBy",
                table: "VentureRelations",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<int>(
                name: "IsActive",
                table: "VentureRelations",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "IsLocked",
                table: "VentureRelations",
                type: "int",
                nullable: false,
                defaultValue: 3);

            migrationBuilder.AddColumn<bool>(
                name: "IsRemoved",
                table: "VentureRelations",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModified",
                table: "VentureRelations",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "LastModifiedBy",
                table: "VentureRelations",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Created",
                table: "VentureProbabilities",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedBy",
                table: "VentureProbabilities",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<int>(
                name: "IsActive",
                table: "VentureProbabilities",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "IsLocked",
                table: "VentureProbabilities",
                type: "int",
                nullable: false,
                defaultValue: 3);

            migrationBuilder.AddColumn<bool>(
                name: "IsRemoved",
                table: "VentureProbabilities",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModified",
                table: "VentureProbabilities",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "LastModifiedBy",
                table: "VentureProbabilities",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "CreatedBy",
                table: "VenturePositiveFactors",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Created",
                table: "VenturePositiveFactors",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "IsActive",
                table: "VenturePositiveFactors",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "IsLocked",
                table: "VenturePositiveFactors",
                type: "int",
                nullable: false,
                defaultValue: 3);

            migrationBuilder.AddColumn<bool>(
                name: "IsRemoved",
                table: "VenturePositiveFactors",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModified",
                table: "VenturePositiveFactors",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "LastModifiedBy",
                table: "VenturePositiveFactors",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Created",
                table: "VenturePeriods",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedBy",
                table: "VenturePeriods",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<int>(
                name: "IsActive",
                table: "VenturePeriods",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "IsLocked",
                table: "VenturePeriods",
                type: "int",
                nullable: false,
                defaultValue: 3);

            migrationBuilder.AddColumn<bool>(
                name: "IsRemoved",
                table: "VenturePeriods",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModified",
                table: "VenturePeriods",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "LastModifiedBy",
                table: "VenturePeriods",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "CreatedBy",
                table: "VentureMerges",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Created",
                table: "VentureMerges",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "IsActive",
                table: "VentureMerges",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "IsLocked",
                table: "VentureMerges",
                type: "int",
                nullable: false,
                defaultValue: 3);

            migrationBuilder.AddColumn<bool>(
                name: "IsRemoved",
                table: "VentureMerges",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModified",
                table: "VentureMerges",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "LastModifiedBy",
                table: "VentureMerges",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Created",
                table: "VentureControlTypes",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedBy",
                table: "VentureControlTypes",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<int>(
                name: "IsActive",
                table: "VentureControlTypes",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "IsLocked",
                table: "VentureControlTypes",
                type: "int",
                nullable: false,
                defaultValue: 3);

            migrationBuilder.AddColumn<bool>(
                name: "IsRemoved",
                table: "VentureControlTypes",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModified",
                table: "VentureControlTypes",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "LastModifiedBy",
                table: "VentureControlTypes",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Created",
                table: "VentureControlStatuses",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedBy",
                table: "VentureControlStatuses",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<int>(
                name: "IsActive",
                table: "VentureControlStatuses",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "IsLocked",
                table: "VentureControlStatuses",
                type: "int",
                nullable: false,
                defaultValue: 3);

            migrationBuilder.AddColumn<bool>(
                name: "IsRemoved",
                table: "VentureControlStatuses",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModified",
                table: "VentureControlStatuses",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "LastModifiedBy",
                table: "VentureControlStatuses",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "CreatedBy",
                table: "VentureControls",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Created",
                table: "VentureControls",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "IsActive",
                table: "VentureControls",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "IsLocked",
                table: "VentureControls",
                type: "int",
                nullable: false,
                defaultValue: 3);

            migrationBuilder.AddColumn<bool>(
                name: "IsRemoved",
                table: "VentureControls",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModified",
                table: "VentureControls",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "LastModifiedBy",
                table: "VentureControls",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Created",
                table: "VentureColumns",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedBy",
                table: "VentureColumns",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<int>(
                name: "IsActive",
                table: "VentureColumns",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "IsLocked",
                table: "VentureColumns",
                type: "int",
                nullable: false,
                defaultValue: 3);

            migrationBuilder.AddColumn<bool>(
                name: "IsRemoved",
                table: "VentureColumns",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModified",
                table: "VentureColumns",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "LastModifiedBy",
                table: "VentureColumns",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "CreatedBy",
                table: "VentureAnalyses",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Created",
                table: "VentureAnalyses",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "IsActive",
                table: "VentureAnalyses",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "IsLocked",
                table: "VentureAnalyses",
                type: "int",
                nullable: false,
                defaultValue: 3);

            migrationBuilder.AddColumn<bool>(
                name: "IsRemoved",
                table: "VentureAnalyses",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModified",
                table: "VentureAnalyses",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "LastModifiedBy",
                table: "VentureAnalyses",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Created",
                table: "VentureAgents",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedBy",
                table: "VentureAgents",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<int>(
                name: "IsActive",
                table: "VentureAgents",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "IsLocked",
                table: "VentureAgents",
                type: "int",
                nullable: false,
                defaultValue: 3);

            migrationBuilder.AddColumn<bool>(
                name: "IsRemoved",
                table: "VentureAgents",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModified",
                table: "VentureAgents",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "LastModifiedBy",
                table: "VentureAgents",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Created",
                table: "Urgencies",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedBy",
                table: "Urgencies",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<int>(
                name: "IsActive",
                table: "Urgencies",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "IsLocked",
                table: "Urgencies",
                type: "int",
                nullable: false,
                defaultValue: 3);

            migrationBuilder.AddColumn<bool>(
                name: "IsRemoved",
                table: "Urgencies",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModified",
                table: "Urgencies",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "LastModifiedBy",
                table: "Urgencies",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Created",
                table: "StrategyImpactItems",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedBy",
                table: "StrategyImpactItems",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<int>(
                name: "IsActive",
                table: "StrategyImpactItems",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "IsLocked",
                table: "StrategyImpactItems",
                type: "int",
                nullable: false,
                defaultValue: 3);

            migrationBuilder.AddColumn<bool>(
                name: "IsRemoved",
                table: "StrategyImpactItems",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModified",
                table: "StrategyImpactItems",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "LastModifiedBy",
                table: "StrategyImpactItems",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Created",
                table: "RiskStrategies",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedBy",
                table: "RiskStrategies",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<int>(
                name: "IsActive",
                table: "RiskStrategies",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "IsLocked",
                table: "RiskStrategies",
                type: "int",
                nullable: false,
                defaultValue: 3);

            migrationBuilder.AddColumn<bool>(
                name: "IsRemoved",
                table: "RiskStrategies",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModified",
                table: "RiskStrategies",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "LastModifiedBy",
                table: "RiskStrategies",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Created",
                table: "RiskSeverities",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedBy",
                table: "RiskSeverities",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<int>(
                name: "IsActive",
                table: "RiskSeverities",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "IsLocked",
                table: "RiskSeverities",
                type: "int",
                nullable: false,
                defaultValue: 3);

            migrationBuilder.AddColumn<bool>(
                name: "IsRemoved",
                table: "RiskSeverities",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModified",
                table: "RiskSeverities",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "LastModifiedBy",
                table: "RiskSeverities",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "CreatedBy",
                table: "RiskRecords",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Created",
                table: "RiskRecords",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "IsActive",
                table: "RiskRecords",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "IsLocked",
                table: "RiskRecords",
                type: "int",
                nullable: false,
                defaultValue: 3);

            migrationBuilder.AddColumn<bool>(
                name: "IsRemoved",
                table: "RiskRecords",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModified",
                table: "RiskRecords",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "LastModifiedBy",
                table: "RiskRecords",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Created",
                table: "RiskMitigationActions",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedBy",
                table: "RiskMitigationActions",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<int>(
                name: "IsActive",
                table: "RiskMitigationActions",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "IsLocked",
                table: "RiskMitigationActions",
                type: "int",
                nullable: false,
                defaultValue: 3);

            migrationBuilder.AddColumn<bool>(
                name: "IsRemoved",
                table: "RiskMitigationActions",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModified",
                table: "RiskMitigationActions",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "LastModifiedBy",
                table: "RiskMitigationActions",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "CreatedBy",
                table: "RiskIdentifications",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Created",
                table: "RiskIdentifications",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "IsActive",
                table: "RiskIdentifications",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "IsLocked",
                table: "RiskIdentifications",
                type: "int",
                nullable: false,
                defaultValue: 3);

            migrationBuilder.AddColumn<bool>(
                name: "IsRemoved",
                table: "RiskIdentifications",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModified",
                table: "RiskIdentifications",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "LastModifiedBy",
                table: "RiskIdentifications",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "CreatedBy",
                table: "RiskHeaders",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Created",
                table: "RiskHeaders",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "IsActive",
                table: "RiskHeaders",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "IsLocked",
                table: "RiskHeaders",
                type: "int",
                nullable: false,
                defaultValue: 3);

            migrationBuilder.AddColumn<bool>(
                name: "IsRemoved",
                table: "RiskHeaders",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModified",
                table: "RiskHeaders",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "LastModifiedBy",
                table: "RiskHeaders",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Created",
                table: "RiskGrades",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedBy",
                table: "RiskGrades",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<int>(
                name: "IsActive",
                table: "RiskGrades",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "IsLocked",
                table: "RiskGrades",
                type: "int",
                nullable: false,
                defaultValue: 3);

            migrationBuilder.AddColumn<bool>(
                name: "IsRemoved",
                table: "RiskGrades",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModified",
                table: "RiskGrades",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "LastModifiedBy",
                table: "RiskGrades",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Created",
                table: "RiskFormPermissions",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedBy",
                table: "RiskFormPermissions",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<int>(
                name: "IsActive",
                table: "RiskFormPermissions",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "IsLocked",
                table: "RiskFormPermissions",
                type: "int",
                nullable: false,
                defaultValue: 3);

            migrationBuilder.AddColumn<bool>(
                name: "IsRemoved",
                table: "RiskFormPermissions",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModified",
                table: "RiskFormPermissions",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "LastModifiedBy",
                table: "RiskFormPermissions",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Created",
                table: "RiskDetails",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedBy",
                table: "RiskDetails",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<int>(
                name: "IsActive",
                table: "RiskDetails",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "IsLocked",
                table: "RiskDetails",
                type: "int",
                nullable: false,
                defaultValue: 3);

            migrationBuilder.AddColumn<bool>(
                name: "IsRemoved",
                table: "RiskDetails",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModified",
                table: "RiskDetails",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "LastModifiedBy",
                table: "RiskDetails",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "CreatedBy",
                table: "RiskConversions",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Created",
                table: "RiskConversions",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "IsActive",
                table: "RiskConversions",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "IsLocked",
                table: "RiskConversions",
                type: "int",
                nullable: false,
                defaultValue: 3);

            migrationBuilder.AddColumn<bool>(
                name: "IsRemoved",
                table: "RiskConversions",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModified",
                table: "RiskConversions",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "LastModifiedBy",
                table: "RiskConversions",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Created",
                table: "RiskControls",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedBy",
                table: "RiskControls",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<int>(
                name: "IsActive",
                table: "RiskControls",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "IsLocked",
                table: "RiskControls",
                type: "int",
                nullable: false,
                defaultValue: 3);

            migrationBuilder.AddColumn<bool>(
                name: "IsRemoved",
                table: "RiskControls",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModified",
                table: "RiskControls",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "LastModifiedBy",
                table: "RiskControls",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Created",
                table: "RiskAssessmentForms",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedBy",
                table: "RiskAssessmentForms",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<int>(
                name: "IsActive",
                table: "RiskAssessmentForms",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "IsLocked",
                table: "RiskAssessmentForms",
                type: "int",
                nullable: false,
                defaultValue: 3);

            migrationBuilder.AddColumn<bool>(
                name: "IsRemoved",
                table: "RiskAssessmentForms",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModified",
                table: "RiskAssessmentForms",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "LastModifiedBy",
                table: "RiskAssessmentForms",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "CreatedBy",
                table: "RiskAnalysisLogs",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Created",
                table: "RiskAnalysisLogs",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "IsActive",
                table: "RiskAnalysisLogs",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "IsLocked",
                table: "RiskAnalysisLogs",
                type: "int",
                nullable: false,
                defaultValue: 3);

            migrationBuilder.AddColumn<bool>(
                name: "IsRemoved",
                table: "RiskAnalysisLogs",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModified",
                table: "RiskAnalysisLogs",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "LastModifiedBy",
                table: "RiskAnalysisLogs",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "CreatedBy",
                table: "RiskAnalyses",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Created",
                table: "RiskAnalyses",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "IsActive",
                table: "RiskAnalyses",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "IsLocked",
                table: "RiskAnalyses",
                type: "int",
                nullable: false,
                defaultValue: 3);

            migrationBuilder.AddColumn<bool>(
                name: "IsRemoved",
                table: "RiskAnalyses",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModified",
                table: "RiskAnalyses",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "LastModifiedBy",
                table: "RiskAnalyses",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Created",
                table: "ProcessSteps",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedBy",
                table: "ProcessSteps",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<int>(
                name: "IsActive",
                table: "ProcessSteps",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "IsLocked",
                table: "ProcessSteps",
                type: "int",
                nullable: false,
                defaultValue: 3);

            migrationBuilder.AddColumn<bool>(
                name: "IsRemoved",
                table: "ProcessSteps",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModified",
                table: "ProcessSteps",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "LastModifiedBy",
                table: "ProcessSteps",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Created",
                table: "ProcessPeriods",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedBy",
                table: "ProcessPeriods",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<int>(
                name: "IsActive",
                table: "ProcessPeriods",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "IsLocked",
                table: "ProcessPeriods",
                type: "int",
                nullable: false,
                defaultValue: 3);

            migrationBuilder.AddColumn<bool>(
                name: "IsRemoved",
                table: "ProcessPeriods",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModified",
                table: "ProcessPeriods",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "LastModifiedBy",
                table: "ProcessPeriods",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "CreatedBy",
                table: "JobHazards",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Created",
                table: "JobHazards",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "IsActive",
                table: "JobHazards",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "IsLocked",
                table: "JobHazards",
                type: "int",
                nullable: false,
                defaultValue: 3);

            migrationBuilder.AddColumn<bool>(
                name: "IsRemoved",
                table: "JobHazards",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModified",
                table: "JobHazards",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "LastModifiedBy",
                table: "JobHazards",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Created",
                table: "JobHazardPeriods",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedBy",
                table: "JobHazardPeriods",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<int>(
                name: "IsActive",
                table: "JobHazardPeriods",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "IsLocked",
                table: "JobHazardPeriods",
                type: "int",
                nullable: false,
                defaultValue: 3);

            migrationBuilder.AddColumn<bool>(
                name: "IsRemoved",
                table: "JobHazardPeriods",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModified",
                table: "JobHazardPeriods",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "LastModifiedBy",
                table: "JobHazardPeriods",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "CreatedBy",
                table: "JobHazardFactors",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Created",
                table: "JobHazardFactors",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "IsActive",
                table: "JobHazardFactors",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "IsLocked",
                table: "JobHazardFactors",
                type: "int",
                nullable: false,
                defaultValue: 3);

            migrationBuilder.AddColumn<bool>(
                name: "IsRemoved",
                table: "JobHazardFactors",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModified",
                table: "JobHazardFactors",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "LastModifiedBy",
                table: "JobHazardFactors",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "CreatedBy",
                table: "JobHazardAnalyses",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Created",
                table: "JobHazardAnalyses",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "IsActive",
                table: "JobHazardAnalyses",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "IsLocked",
                table: "JobHazardAnalyses",
                type: "int",
                nullable: false,
                defaultValue: 3);

            migrationBuilder.AddColumn<bool>(
                name: "IsRemoved",
                table: "JobHazardAnalyses",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModified",
                table: "JobHazardAnalyses",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "LastModifiedBy",
                table: "JobHazardAnalyses",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Created",
                table: "InternalRiskTypes",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedBy",
                table: "InternalRiskTypes",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<int>(
                name: "IsActive",
                table: "InternalRiskTypes",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "IsLocked",
                table: "InternalRiskTypes",
                type: "int",
                nullable: false,
                defaultValue: 3);

            migrationBuilder.AddColumn<bool>(
                name: "IsRemoved",
                table: "InternalRiskTypes",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModified",
                table: "InternalRiskTypes",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "LastModifiedBy",
                table: "InternalRiskTypes",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Created",
                table: "Intensities",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedBy",
                table: "Intensities",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<int>(
                name: "IsActive",
                table: "Intensities",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "IsLocked",
                table: "Intensities",
                type: "int",
                nullable: false,
                defaultValue: 3);

            migrationBuilder.AddColumn<bool>(
                name: "IsRemoved",
                table: "Intensities",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModified",
                table: "Intensities",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "LastModifiedBy",
                table: "Intensities",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Created",
                table: "ImportLayouts",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedBy",
                table: "ImportLayouts",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<int>(
                name: "IsActive",
                table: "ImportLayouts",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "IsLocked",
                table: "ImportLayouts",
                type: "int",
                nullable: false,
                defaultValue: 3);

            migrationBuilder.AddColumn<bool>(
                name: "IsRemoved",
                table: "ImportLayouts",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModified",
                table: "ImportLayouts",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "LastModifiedBy",
                table: "ImportLayouts",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Created",
                table: "ImportFields",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedBy",
                table: "ImportFields",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<int>(
                name: "IsActive",
                table: "ImportFields",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "IsLocked",
                table: "ImportFields",
                type: "int",
                nullable: false,
                defaultValue: 3);

            migrationBuilder.AddColumn<bool>(
                name: "IsRemoved",
                table: "ImportFields",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModified",
                table: "ImportFields",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "LastModifiedBy",
                table: "ImportFields",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Created",
                table: "ImpactScopes",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedBy",
                table: "ImpactScopes",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<int>(
                name: "IsActive",
                table: "ImpactScopes",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "IsLocked",
                table: "ImpactScopes",
                type: "int",
                nullable: false,
                defaultValue: 3);

            migrationBuilder.AddColumn<bool>(
                name: "IsRemoved",
                table: "ImpactScopes",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModified",
                table: "ImpactScopes",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "LastModifiedBy",
                table: "ImpactScopes",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Created",
                table: "Impacts",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedBy",
                table: "Impacts",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<int>(
                name: "IsActive",
                table: "Impacts",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "IsLocked",
                table: "Impacts",
                type: "int",
                nullable: false,
                defaultValue: 3);

            migrationBuilder.AddColumn<bool>(
                name: "IsRemoved",
                table: "Impacts",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModified",
                table: "Impacts",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "LastModifiedBy",
                table: "Impacts",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Created",
                table: "IdentificationManagementComments",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedBy",
                table: "IdentificationManagementComments",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<int>(
                name: "IsActive",
                table: "IdentificationManagementComments",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "IsLocked",
                table: "IdentificationManagementComments",
                type: "int",
                nullable: false,
                defaultValue: 3);

            migrationBuilder.AddColumn<bool>(
                name: "IsRemoved",
                table: "IdentificationManagementComments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModified",
                table: "IdentificationManagementComments",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "LastModifiedBy",
                table: "IdentificationManagementComments",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Created",
                table: "IdentificationControlComments",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedBy",
                table: "IdentificationControlComments",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<int>(
                name: "IsActive",
                table: "IdentificationControlComments",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "IsLocked",
                table: "IdentificationControlComments",
                type: "int",
                nullable: false,
                defaultValue: 3);

            migrationBuilder.AddColumn<bool>(
                name: "IsRemoved",
                table: "IdentificationControlComments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModified",
                table: "IdentificationControlComments",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "LastModifiedBy",
                table: "IdentificationControlComments",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Created",
                table: "HazardTypes",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedBy",
                table: "HazardTypes",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<int>(
                name: "IsActive",
                table: "HazardTypes",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "IsLocked",
                table: "HazardTypes",
                type: "int",
                nullable: false,
                defaultValue: 3);

            migrationBuilder.AddColumn<bool>(
                name: "IsRemoved",
                table: "HazardTypes",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModified",
                table: "HazardTypes",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "LastModifiedBy",
                table: "HazardTypes",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Created",
                table: "FormDefinitions",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedBy",
                table: "FormDefinitions",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<int>(
                name: "IsActive",
                table: "FormDefinitions",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "IsLocked",
                table: "FormDefinitions",
                type: "int",
                nullable: false,
                defaultValue: 3);

            migrationBuilder.AddColumn<bool>(
                name: "IsRemoved",
                table: "FormDefinitions",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModified",
                table: "FormDefinitions",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "LastModifiedBy",
                table: "FormDefinitions",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Created",
                table: "EnvironmentalTemplateUnits",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedBy",
                table: "EnvironmentalTemplateUnits",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<int>(
                name: "IsActive",
                table: "EnvironmentalTemplateUnits",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "IsLocked",
                table: "EnvironmentalTemplateUnits",
                type: "int",
                nullable: false,
                defaultValue: 3);

            migrationBuilder.AddColumn<bool>(
                name: "IsRemoved",
                table: "EnvironmentalTemplateUnits",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModified",
                table: "EnvironmentalTemplateUnits",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "LastModifiedBy",
                table: "EnvironmentalTemplateUnits",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Created",
                table: "EnvironmentalTemplateAspects",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedBy",
                table: "EnvironmentalTemplateAspects",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<int>(
                name: "IsActive",
                table: "EnvironmentalTemplateAspects",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "IsLocked",
                table: "EnvironmentalTemplateAspects",
                type: "int",
                nullable: false,
                defaultValue: 3);

            migrationBuilder.AddColumn<bool>(
                name: "IsRemoved",
                table: "EnvironmentalTemplateAspects",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModified",
                table: "EnvironmentalTemplateAspects",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "LastModifiedBy",
                table: "EnvironmentalTemplateAspects",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Created",
                table: "EnvironmentalTemplateActivities",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedBy",
                table: "EnvironmentalTemplateActivities",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<int>(
                name: "IsActive",
                table: "EnvironmentalTemplateActivities",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "IsLocked",
                table: "EnvironmentalTemplateActivities",
                type: "int",
                nullable: false,
                defaultValue: 3);

            migrationBuilder.AddColumn<bool>(
                name: "IsRemoved",
                table: "EnvironmentalTemplateActivities",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModified",
                table: "EnvironmentalTemplateActivities",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "LastModifiedBy",
                table: "EnvironmentalTemplateActivities",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Created",
                table: "EnvironmentalParameters",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedBy",
                table: "EnvironmentalParameters",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<int>(
                name: "IsActive",
                table: "EnvironmentalParameters",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "IsLocked",
                table: "EnvironmentalParameters",
                type: "int",
                nullable: false,
                defaultValue: 3);

            migrationBuilder.AddColumn<bool>(
                name: "IsRemoved",
                table: "EnvironmentalParameters",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModified",
                table: "EnvironmentalParameters",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "LastModifiedBy",
                table: "EnvironmentalParameters",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Created",
                table: "EnvironmentalMeasurements",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedBy",
                table: "EnvironmentalMeasurements",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<int>(
                name: "IsActive",
                table: "EnvironmentalMeasurements",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "IsLocked",
                table: "EnvironmentalMeasurements",
                type: "int",
                nullable: false,
                defaultValue: 3);

            migrationBuilder.AddColumn<bool>(
                name: "IsRemoved",
                table: "EnvironmentalMeasurements",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModified",
                table: "EnvironmentalMeasurements",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "LastModifiedBy",
                table: "EnvironmentalMeasurements",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Created",
                table: "EnvironmentalEffects",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedBy",
                table: "EnvironmentalEffects",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<int>(
                name: "IsActive",
                table: "EnvironmentalEffects",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "IsLocked",
                table: "EnvironmentalEffects",
                type: "int",
                nullable: false,
                defaultValue: 3);

            migrationBuilder.AddColumn<bool>(
                name: "IsRemoved",
                table: "EnvironmentalEffects",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModified",
                table: "EnvironmentalEffects",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "LastModifiedBy",
                table: "EnvironmentalEffects",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Created",
                table: "EnvironmentalEffectLinks",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedBy",
                table: "EnvironmentalEffectLinks",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<int>(
                name: "IsActive",
                table: "EnvironmentalEffectLinks",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "IsLocked",
                table: "EnvironmentalEffectLinks",
                type: "int",
                nullable: false,
                defaultValue: 3);

            migrationBuilder.AddColumn<bool>(
                name: "IsRemoved",
                table: "EnvironmentalEffectLinks",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModified",
                table: "EnvironmentalEffectLinks",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "LastModifiedBy",
                table: "EnvironmentalEffectLinks",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "CreatedBy",
                table: "EnvironmentalAssessments",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Created",
                table: "EnvironmentalAssessments",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "IsActive",
                table: "EnvironmentalAssessments",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "IsLocked",
                table: "EnvironmentalAssessments",
                type: "int",
                nullable: false,
                defaultValue: 3);

            migrationBuilder.AddColumn<bool>(
                name: "IsRemoved",
                table: "EnvironmentalAssessments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModified",
                table: "EnvironmentalAssessments",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "LastModifiedBy",
                table: "EnvironmentalAssessments",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Created",
                table: "EnvironmentalAssessmentDetails",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedBy",
                table: "EnvironmentalAssessmentDetails",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<int>(
                name: "IsActive",
                table: "EnvironmentalAssessmentDetails",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "IsLocked",
                table: "EnvironmentalAssessmentDetails",
                type: "int",
                nullable: false,
                defaultValue: 3);

            migrationBuilder.AddColumn<bool>(
                name: "IsRemoved",
                table: "EnvironmentalAssessmentDetails",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModified",
                table: "EnvironmentalAssessmentDetails",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "LastModifiedBy",
                table: "EnvironmentalAssessmentDetails",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Created",
                table: "EnvironmentalAspects",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedBy",
                table: "EnvironmentalAspects",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<int>(
                name: "IsActive",
                table: "EnvironmentalAspects",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "IsLocked",
                table: "EnvironmentalAspects",
                type: "int",
                nullable: false,
                defaultValue: 3);

            migrationBuilder.AddColumn<bool>(
                name: "IsRemoved",
                table: "EnvironmentalAspects",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModified",
                table: "EnvironmentalAspects",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "LastModifiedBy",
                table: "EnvironmentalAspects",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Created",
                table: "EnvironmentalAspectDefaults",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedBy",
                table: "EnvironmentalAspectDefaults",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<int>(
                name: "IsActive",
                table: "EnvironmentalAspectDefaults",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "IsLocked",
                table: "EnvironmentalAspectDefaults",
                type: "int",
                nullable: false,
                defaultValue: 3);

            migrationBuilder.AddColumn<bool>(
                name: "IsRemoved",
                table: "EnvironmentalAspectDefaults",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModified",
                table: "EnvironmentalAspectDefaults",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "LastModifiedBy",
                table: "EnvironmentalAspectDefaults",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Created",
                table: "EnvironmentalActivities",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedBy",
                table: "EnvironmentalActivities",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<int>(
                name: "IsActive",
                table: "EnvironmentalActivities",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "IsLocked",
                table: "EnvironmentalActivities",
                type: "int",
                nullable: false,
                defaultValue: 3);

            migrationBuilder.AddColumn<bool>(
                name: "IsRemoved",
                table: "EnvironmentalActivities",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModified",
                table: "EnvironmentalActivities",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "LastModifiedBy",
                table: "EnvironmentalActivities",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Created",
                table: "Durations",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedBy",
                table: "Durations",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<int>(
                name: "IsActive",
                table: "Durations",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "IsLocked",
                table: "Durations",
                type: "int",
                nullable: false,
                defaultValue: 3);

            migrationBuilder.AddColumn<bool>(
                name: "IsRemoved",
                table: "Durations",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModified",
                table: "Durations",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "LastModifiedBy",
                table: "Durations",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Created",
                table: "DominoEffects",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedBy",
                table: "DominoEffects",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<int>(
                name: "IsActive",
                table: "DominoEffects",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "IsLocked",
                table: "DominoEffects",
                type: "int",
                nullable: false,
                defaultValue: 3);

            migrationBuilder.AddColumn<bool>(
                name: "IsRemoved",
                table: "DominoEffects",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModified",
                table: "DominoEffects",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "LastModifiedBy",
                table: "DominoEffects",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "CreatedBy",
                table: "ControlHeaders",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Created",
                table: "ControlHeaders",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "IsActive",
                table: "ControlHeaders",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "IsLocked",
                table: "ControlHeaders",
                type: "int",
                nullable: false,
                defaultValue: 3);

            migrationBuilder.AddColumn<bool>(
                name: "IsRemoved",
                table: "ControlHeaders",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModified",
                table: "ControlHeaders",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "LastModifiedBy",
                table: "ControlHeaders",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Created",
                table: "ControlDetails",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedBy",
                table: "ControlDetails",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<int>(
                name: "IsActive",
                table: "ControlDetails",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "IsLocked",
                table: "ControlDetails",
                type: "int",
                nullable: false,
                defaultValue: 3);

            migrationBuilder.AddColumn<bool>(
                name: "IsRemoved",
                table: "ControlDetails",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModified",
                table: "ControlDetails",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "LastModifiedBy",
                table: "ControlDetails",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Created",
                table: "Complexities",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedBy",
                table: "Complexities",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<int>(
                name: "IsActive",
                table: "Complexities",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "IsLocked",
                table: "Complexities",
                type: "int",
                nullable: false,
                defaultValue: 3);

            migrationBuilder.AddColumn<bool>(
                name: "IsRemoved",
                table: "Complexities",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModified",
                table: "Complexities",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "LastModifiedBy",
                table: "Complexities",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Created",
                table: "Compatibilities",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedBy",
                table: "Compatibilities",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<int>(
                name: "IsActive",
                table: "Compatibilities",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "IsLocked",
                table: "Compatibilities",
                type: "int",
                nullable: false,
                defaultValue: 3);

            migrationBuilder.AddColumn<bool>(
                name: "IsRemoved",
                table: "Compatibilities",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModified",
                table: "Compatibilities",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "LastModifiedBy",
                table: "Compatibilities",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Created",
                table: "Approaches",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedBy",
                table: "Approaches",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<int>(
                name: "IsActive",
                table: "Approaches",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "IsLocked",
                table: "Approaches",
                type: "int",
                nullable: false,
                defaultValue: 3);

            migrationBuilder.AddColumn<bool>(
                name: "IsRemoved",
                table: "Approaches",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModified",
                table: "Approaches",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "LastModifiedBy",
                table: "Approaches",
                type: "uniqueidentifier",
                nullable: true);

        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

            migrationBuilder.DropColumn(
                name: "Created",
                table: "Workflows");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "Workflows");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "Workflows");

            migrationBuilder.DropColumn(
                name: "IsLocked",
                table: "Workflows");

            migrationBuilder.DropColumn(
                name: "IsRemoved",
                table: "Workflows");

            migrationBuilder.DropColumn(
                name: "LastModified",
                table: "Workflows");

            migrationBuilder.DropColumn(
                name: "LastModifiedBy",
                table: "Workflows");

            migrationBuilder.DropColumn(
                name: "Created",
                table: "VentureStrategyImpacts");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "VentureStrategyImpacts");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "VentureStrategyImpacts");

            migrationBuilder.DropColumn(
                name: "IsLocked",
                table: "VentureStrategyImpacts");

            migrationBuilder.DropColumn(
                name: "IsRemoved",
                table: "VentureStrategyImpacts");

            migrationBuilder.DropColumn(
                name: "LastModified",
                table: "VentureStrategyImpacts");

            migrationBuilder.DropColumn(
                name: "LastModifiedBy",
                table: "VentureStrategyImpacts");

            migrationBuilder.DropColumn(
                name: "Created",
                table: "Ventures");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "Ventures");

            migrationBuilder.DropColumn(
                name: "IsLocked",
                table: "Ventures");

            migrationBuilder.DropColumn(
                name: "IsRemoved",
                table: "Ventures");

            migrationBuilder.DropColumn(
                name: "LastModified",
                table: "Ventures");

            migrationBuilder.DropColumn(
                name: "LastModifiedBy",
                table: "Ventures");

            migrationBuilder.DropColumn(
                name: "Created",
                table: "VentureResponsibleUnits");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "VentureResponsibleUnits");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "VentureResponsibleUnits");

            migrationBuilder.DropColumn(
                name: "IsLocked",
                table: "VentureResponsibleUnits");

            migrationBuilder.DropColumn(
                name: "IsRemoved",
                table: "VentureResponsibleUnits");

            migrationBuilder.DropColumn(
                name: "LastModified",
                table: "VentureResponsibleUnits");

            migrationBuilder.DropColumn(
                name: "LastModifiedBy",
                table: "VentureResponsibleUnits");

            migrationBuilder.DropColumn(
                name: "Created",
                table: "VentureResponsibilities");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "VentureResponsibilities");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "VentureResponsibilities");

            migrationBuilder.DropColumn(
                name: "IsLocked",
                table: "VentureResponsibilities");

            migrationBuilder.DropColumn(
                name: "IsRemoved",
                table: "VentureResponsibilities");

            migrationBuilder.DropColumn(
                name: "LastModified",
                table: "VentureResponsibilities");

            migrationBuilder.DropColumn(
                name: "LastModifiedBy",
                table: "VentureResponsibilities");

            migrationBuilder.DropColumn(
                name: "Created",
                table: "VentureResponses");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "VentureResponses");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "VentureResponses");

            migrationBuilder.DropColumn(
                name: "IsLocked",
                table: "VentureResponses");

            migrationBuilder.DropColumn(
                name: "IsRemoved",
                table: "VentureResponses");

            migrationBuilder.DropColumn(
                name: "LastModified",
                table: "VentureResponses");

            migrationBuilder.DropColumn(
                name: "LastModifiedBy",
                table: "VentureResponses");

            migrationBuilder.DropColumn(
                name: "Created",
                table: "VentureRelations");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "VentureRelations");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "VentureRelations");

            migrationBuilder.DropColumn(
                name: "IsLocked",
                table: "VentureRelations");

            migrationBuilder.DropColumn(
                name: "IsRemoved",
                table: "VentureRelations");

            migrationBuilder.DropColumn(
                name: "LastModified",
                table: "VentureRelations");

            migrationBuilder.DropColumn(
                name: "LastModifiedBy",
                table: "VentureRelations");

            migrationBuilder.DropColumn(
                name: "Created",
                table: "VentureProbabilities");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "VentureProbabilities");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "VentureProbabilities");

            migrationBuilder.DropColumn(
                name: "IsLocked",
                table: "VentureProbabilities");

            migrationBuilder.DropColumn(
                name: "IsRemoved",
                table: "VentureProbabilities");

            migrationBuilder.DropColumn(
                name: "LastModified",
                table: "VentureProbabilities");

            migrationBuilder.DropColumn(
                name: "LastModifiedBy",
                table: "VentureProbabilities");

            migrationBuilder.DropColumn(
                name: "Created",
                table: "VenturePositiveFactors");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "VenturePositiveFactors");

            migrationBuilder.DropColumn(
                name: "IsLocked",
                table: "VenturePositiveFactors");

            migrationBuilder.DropColumn(
                name: "IsRemoved",
                table: "VenturePositiveFactors");

            migrationBuilder.DropColumn(
                name: "LastModified",
                table: "VenturePositiveFactors");

            migrationBuilder.DropColumn(
                name: "LastModifiedBy",
                table: "VenturePositiveFactors");

            migrationBuilder.DropColumn(
                name: "Created",
                table: "VenturePeriods");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "VenturePeriods");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "VenturePeriods");

            migrationBuilder.DropColumn(
                name: "IsLocked",
                table: "VenturePeriods");

            migrationBuilder.DropColumn(
                name: "IsRemoved",
                table: "VenturePeriods");

            migrationBuilder.DropColumn(
                name: "LastModified",
                table: "VenturePeriods");

            migrationBuilder.DropColumn(
                name: "LastModifiedBy",
                table: "VenturePeriods");

            migrationBuilder.DropColumn(
                name: "Created",
                table: "VentureMerges");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "VentureMerges");

            migrationBuilder.DropColumn(
                name: "IsLocked",
                table: "VentureMerges");

            migrationBuilder.DropColumn(
                name: "IsRemoved",
                table: "VentureMerges");

            migrationBuilder.DropColumn(
                name: "LastModified",
                table: "VentureMerges");

            migrationBuilder.DropColumn(
                name: "LastModifiedBy",
                table: "VentureMerges");

            migrationBuilder.DropColumn(
                name: "Created",
                table: "VentureControlTypes");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "VentureControlTypes");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "VentureControlTypes");

            migrationBuilder.DropColumn(
                name: "IsLocked",
                table: "VentureControlTypes");

            migrationBuilder.DropColumn(
                name: "IsRemoved",
                table: "VentureControlTypes");

            migrationBuilder.DropColumn(
                name: "LastModified",
                table: "VentureControlTypes");

            migrationBuilder.DropColumn(
                name: "LastModifiedBy",
                table: "VentureControlTypes");

            migrationBuilder.DropColumn(
                name: "Created",
                table: "VentureControlStatuses");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "VentureControlStatuses");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "VentureControlStatuses");

            migrationBuilder.DropColumn(
                name: "IsLocked",
                table: "VentureControlStatuses");

            migrationBuilder.DropColumn(
                name: "IsRemoved",
                table: "VentureControlStatuses");

            migrationBuilder.DropColumn(
                name: "LastModified",
                table: "VentureControlStatuses");

            migrationBuilder.DropColumn(
                name: "LastModifiedBy",
                table: "VentureControlStatuses");

            migrationBuilder.DropColumn(
                name: "Created",
                table: "VentureControls");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "VentureControls");

            migrationBuilder.DropColumn(
                name: "IsLocked",
                table: "VentureControls");

            migrationBuilder.DropColumn(
                name: "IsRemoved",
                table: "VentureControls");

            migrationBuilder.DropColumn(
                name: "LastModified",
                table: "VentureControls");

            migrationBuilder.DropColumn(
                name: "LastModifiedBy",
                table: "VentureControls");

            migrationBuilder.DropColumn(
                name: "Created",
                table: "VentureColumns");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "VentureColumns");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "VentureColumns");

            migrationBuilder.DropColumn(
                name: "IsLocked",
                table: "VentureColumns");

            migrationBuilder.DropColumn(
                name: "IsRemoved",
                table: "VentureColumns");

            migrationBuilder.DropColumn(
                name: "LastModified",
                table: "VentureColumns");

            migrationBuilder.DropColumn(
                name: "LastModifiedBy",
                table: "VentureColumns");

            migrationBuilder.DropColumn(
                name: "Created",
                table: "VentureAnalyses");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "VentureAnalyses");

            migrationBuilder.DropColumn(
                name: "IsLocked",
                table: "VentureAnalyses");

            migrationBuilder.DropColumn(
                name: "IsRemoved",
                table: "VentureAnalyses");

            migrationBuilder.DropColumn(
                name: "LastModified",
                table: "VentureAnalyses");

            migrationBuilder.DropColumn(
                name: "LastModifiedBy",
                table: "VentureAnalyses");

            migrationBuilder.DropColumn(
                name: "Created",
                table: "VentureAgents");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "VentureAgents");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "VentureAgents");

            migrationBuilder.DropColumn(
                name: "IsLocked",
                table: "VentureAgents");

            migrationBuilder.DropColumn(
                name: "IsRemoved",
                table: "VentureAgents");

            migrationBuilder.DropColumn(
                name: "LastModified",
                table: "VentureAgents");

            migrationBuilder.DropColumn(
                name: "LastModifiedBy",
                table: "VentureAgents");

            migrationBuilder.DropColumn(
                name: "Created",
                table: "Urgencies");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "Urgencies");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "Urgencies");

            migrationBuilder.DropColumn(
                name: "IsLocked",
                table: "Urgencies");

            migrationBuilder.DropColumn(
                name: "IsRemoved",
                table: "Urgencies");

            migrationBuilder.DropColumn(
                name: "LastModified",
                table: "Urgencies");

            migrationBuilder.DropColumn(
                name: "LastModifiedBy",
                table: "Urgencies");

            migrationBuilder.DropColumn(
                name: "Created",
                table: "StrategyImpactItems");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "StrategyImpactItems");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "StrategyImpactItems");

            migrationBuilder.DropColumn(
                name: "IsLocked",
                table: "StrategyImpactItems");

            migrationBuilder.DropColumn(
                name: "IsRemoved",
                table: "StrategyImpactItems");

            migrationBuilder.DropColumn(
                name: "LastModified",
                table: "StrategyImpactItems");

            migrationBuilder.DropColumn(
                name: "LastModifiedBy",
                table: "StrategyImpactItems");

            migrationBuilder.DropColumn(
                name: "Created",
                table: "RiskStrategies");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "RiskStrategies");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "RiskStrategies");

            migrationBuilder.DropColumn(
                name: "IsLocked",
                table: "RiskStrategies");

            migrationBuilder.DropColumn(
                name: "IsRemoved",
                table: "RiskStrategies");

            migrationBuilder.DropColumn(
                name: "LastModified",
                table: "RiskStrategies");

            migrationBuilder.DropColumn(
                name: "LastModifiedBy",
                table: "RiskStrategies");

            migrationBuilder.DropColumn(
                name: "Created",
                table: "RiskSeverities");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "RiskSeverities");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "RiskSeverities");

            migrationBuilder.DropColumn(
                name: "IsLocked",
                table: "RiskSeverities");

            migrationBuilder.DropColumn(
                name: "IsRemoved",
                table: "RiskSeverities");

            migrationBuilder.DropColumn(
                name: "LastModified",
                table: "RiskSeverities");

            migrationBuilder.DropColumn(
                name: "LastModifiedBy",
                table: "RiskSeverities");

            migrationBuilder.DropColumn(
                name: "Created",
                table: "RiskRecords");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "RiskRecords");

            migrationBuilder.DropColumn(
                name: "IsLocked",
                table: "RiskRecords");

            migrationBuilder.DropColumn(
                name: "IsRemoved",
                table: "RiskRecords");

            migrationBuilder.DropColumn(
                name: "LastModified",
                table: "RiskRecords");

            migrationBuilder.DropColumn(
                name: "LastModifiedBy",
                table: "RiskRecords");

            migrationBuilder.DropColumn(
                name: "Created",
                table: "RiskMitigationActions");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "RiskMitigationActions");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "RiskMitigationActions");

            migrationBuilder.DropColumn(
                name: "IsLocked",
                table: "RiskMitigationActions");

            migrationBuilder.DropColumn(
                name: "IsRemoved",
                table: "RiskMitigationActions");

            migrationBuilder.DropColumn(
                name: "LastModified",
                table: "RiskMitigationActions");

            migrationBuilder.DropColumn(
                name: "LastModifiedBy",
                table: "RiskMitigationActions");

            migrationBuilder.DropColumn(
                name: "Created",
                table: "RiskIdentifications");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "RiskIdentifications");

            migrationBuilder.DropColumn(
                name: "IsLocked",
                table: "RiskIdentifications");

            migrationBuilder.DropColumn(
                name: "IsRemoved",
                table: "RiskIdentifications");

            migrationBuilder.DropColumn(
                name: "LastModified",
                table: "RiskIdentifications");

            migrationBuilder.DropColumn(
                name: "LastModifiedBy",
                table: "RiskIdentifications");

            migrationBuilder.DropColumn(
                name: "Created",
                table: "RiskHeaders");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "RiskHeaders");

            migrationBuilder.DropColumn(
                name: "IsLocked",
                table: "RiskHeaders");

            migrationBuilder.DropColumn(
                name: "IsRemoved",
                table: "RiskHeaders");

            migrationBuilder.DropColumn(
                name: "LastModified",
                table: "RiskHeaders");

            migrationBuilder.DropColumn(
                name: "LastModifiedBy",
                table: "RiskHeaders");

            migrationBuilder.DropColumn(
                name: "Created",
                table: "RiskGrades");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "RiskGrades");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "RiskGrades");

            migrationBuilder.DropColumn(
                name: "IsLocked",
                table: "RiskGrades");

            migrationBuilder.DropColumn(
                name: "IsRemoved",
                table: "RiskGrades");

            migrationBuilder.DropColumn(
                name: "LastModified",
                table: "RiskGrades");

            migrationBuilder.DropColumn(
                name: "LastModifiedBy",
                table: "RiskGrades");

            migrationBuilder.DropColumn(
                name: "Created",
                table: "RiskFormPermissions");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "RiskFormPermissions");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "RiskFormPermissions");

            migrationBuilder.DropColumn(
                name: "IsLocked",
                table: "RiskFormPermissions");

            migrationBuilder.DropColumn(
                name: "IsRemoved",
                table: "RiskFormPermissions");

            migrationBuilder.DropColumn(
                name: "LastModified",
                table: "RiskFormPermissions");

            migrationBuilder.DropColumn(
                name: "LastModifiedBy",
                table: "RiskFormPermissions");

            migrationBuilder.DropColumn(
                name: "Created",
                table: "RiskDetails");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "RiskDetails");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "RiskDetails");

            migrationBuilder.DropColumn(
                name: "IsLocked",
                table: "RiskDetails");

            migrationBuilder.DropColumn(
                name: "IsRemoved",
                table: "RiskDetails");

            migrationBuilder.DropColumn(
                name: "LastModified",
                table: "RiskDetails");

            migrationBuilder.DropColumn(
                name: "LastModifiedBy",
                table: "RiskDetails");

            migrationBuilder.DropColumn(
                name: "Created",
                table: "RiskConversions");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "RiskConversions");

            migrationBuilder.DropColumn(
                name: "IsLocked",
                table: "RiskConversions");

            migrationBuilder.DropColumn(
                name: "IsRemoved",
                table: "RiskConversions");

            migrationBuilder.DropColumn(
                name: "LastModified",
                table: "RiskConversions");

            migrationBuilder.DropColumn(
                name: "LastModifiedBy",
                table: "RiskConversions");

            migrationBuilder.DropColumn(
                name: "Created",
                table: "RiskControls");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "RiskControls");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "RiskControls");

            migrationBuilder.DropColumn(
                name: "IsLocked",
                table: "RiskControls");

            migrationBuilder.DropColumn(
                name: "IsRemoved",
                table: "RiskControls");

            migrationBuilder.DropColumn(
                name: "LastModified",
                table: "RiskControls");

            migrationBuilder.DropColumn(
                name: "LastModifiedBy",
                table: "RiskControls");

            migrationBuilder.DropColumn(
                name: "Created",
                table: "RiskAssessmentForms");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "RiskAssessmentForms");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "RiskAssessmentForms");

            migrationBuilder.DropColumn(
                name: "IsLocked",
                table: "RiskAssessmentForms");

            migrationBuilder.DropColumn(
                name: "IsRemoved",
                table: "RiskAssessmentForms");

            migrationBuilder.DropColumn(
                name: "LastModified",
                table: "RiskAssessmentForms");

            migrationBuilder.DropColumn(
                name: "LastModifiedBy",
                table: "RiskAssessmentForms");

            migrationBuilder.DropColumn(
                name: "Created",
                table: "RiskAnalysisLogs");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "RiskAnalysisLogs");

            migrationBuilder.DropColumn(
                name: "IsLocked",
                table: "RiskAnalysisLogs");

            migrationBuilder.DropColumn(
                name: "IsRemoved",
                table: "RiskAnalysisLogs");

            migrationBuilder.DropColumn(
                name: "LastModified",
                table: "RiskAnalysisLogs");

            migrationBuilder.DropColumn(
                name: "LastModifiedBy",
                table: "RiskAnalysisLogs");

            migrationBuilder.DropColumn(
                name: "Created",
                table: "RiskAnalyses");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "RiskAnalyses");

            migrationBuilder.DropColumn(
                name: "IsLocked",
                table: "RiskAnalyses");

            migrationBuilder.DropColumn(
                name: "IsRemoved",
                table: "RiskAnalyses");

            migrationBuilder.DropColumn(
                name: "LastModified",
                table: "RiskAnalyses");

            migrationBuilder.DropColumn(
                name: "LastModifiedBy",
                table: "RiskAnalyses");

            migrationBuilder.DropColumn(
                name: "Created",
                table: "ProcessSteps");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "ProcessSteps");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "ProcessSteps");

            migrationBuilder.DropColumn(
                name: "IsLocked",
                table: "ProcessSteps");

            migrationBuilder.DropColumn(
                name: "IsRemoved",
                table: "ProcessSteps");

            migrationBuilder.DropColumn(
                name: "LastModified",
                table: "ProcessSteps");

            migrationBuilder.DropColumn(
                name: "LastModifiedBy",
                table: "ProcessSteps");

            migrationBuilder.DropColumn(
                name: "Created",
                table: "ProcessPeriods");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "ProcessPeriods");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "ProcessPeriods");

            migrationBuilder.DropColumn(
                name: "IsLocked",
                table: "ProcessPeriods");

            migrationBuilder.DropColumn(
                name: "IsRemoved",
                table: "ProcessPeriods");

            migrationBuilder.DropColumn(
                name: "LastModified",
                table: "ProcessPeriods");

            migrationBuilder.DropColumn(
                name: "LastModifiedBy",
                table: "ProcessPeriods");

            migrationBuilder.DropColumn(
                name: "Created",
                table: "JobHazards");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "JobHazards");

            migrationBuilder.DropColumn(
                name: "IsLocked",
                table: "JobHazards");

            migrationBuilder.DropColumn(
                name: "IsRemoved",
                table: "JobHazards");

            migrationBuilder.DropColumn(
                name: "LastModified",
                table: "JobHazards");

            migrationBuilder.DropColumn(
                name: "LastModifiedBy",
                table: "JobHazards");

            migrationBuilder.DropColumn(
                name: "Created",
                table: "JobHazardPeriods");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "JobHazardPeriods");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "JobHazardPeriods");

            migrationBuilder.DropColumn(
                name: "IsLocked",
                table: "JobHazardPeriods");

            migrationBuilder.DropColumn(
                name: "IsRemoved",
                table: "JobHazardPeriods");

            migrationBuilder.DropColumn(
                name: "LastModified",
                table: "JobHazardPeriods");

            migrationBuilder.DropColumn(
                name: "LastModifiedBy",
                table: "JobHazardPeriods");

            migrationBuilder.DropColumn(
                name: "Created",
                table: "JobHazardFactors");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "JobHazardFactors");

            migrationBuilder.DropColumn(
                name: "IsLocked",
                table: "JobHazardFactors");

            migrationBuilder.DropColumn(
                name: "IsRemoved",
                table: "JobHazardFactors");

            migrationBuilder.DropColumn(
                name: "LastModified",
                table: "JobHazardFactors");

            migrationBuilder.DropColumn(
                name: "LastModifiedBy",
                table: "JobHazardFactors");

            migrationBuilder.DropColumn(
                name: "Created",
                table: "JobHazardAnalyses");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "JobHazardAnalyses");

            migrationBuilder.DropColumn(
                name: "IsLocked",
                table: "JobHazardAnalyses");

            migrationBuilder.DropColumn(
                name: "IsRemoved",
                table: "JobHazardAnalyses");

            migrationBuilder.DropColumn(
                name: "LastModified",
                table: "JobHazardAnalyses");

            migrationBuilder.DropColumn(
                name: "LastModifiedBy",
                table: "JobHazardAnalyses");

            migrationBuilder.DropColumn(
                name: "Created",
                table: "InternalRiskTypes");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "InternalRiskTypes");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "InternalRiskTypes");

            migrationBuilder.DropColumn(
                name: "IsLocked",
                table: "InternalRiskTypes");

            migrationBuilder.DropColumn(
                name: "IsRemoved",
                table: "InternalRiskTypes");

            migrationBuilder.DropColumn(
                name: "LastModified",
                table: "InternalRiskTypes");

            migrationBuilder.DropColumn(
                name: "LastModifiedBy",
                table: "InternalRiskTypes");

            migrationBuilder.DropColumn(
                name: "Created",
                table: "Intensities");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "Intensities");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "Intensities");

            migrationBuilder.DropColumn(
                name: "IsLocked",
                table: "Intensities");

            migrationBuilder.DropColumn(
                name: "IsRemoved",
                table: "Intensities");

            migrationBuilder.DropColumn(
                name: "LastModified",
                table: "Intensities");

            migrationBuilder.DropColumn(
                name: "LastModifiedBy",
                table: "Intensities");

            migrationBuilder.DropColumn(
                name: "Created",
                table: "ImportLayouts");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "ImportLayouts");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "ImportLayouts");

            migrationBuilder.DropColumn(
                name: "IsLocked",
                table: "ImportLayouts");

            migrationBuilder.DropColumn(
                name: "IsRemoved",
                table: "ImportLayouts");

            migrationBuilder.DropColumn(
                name: "LastModified",
                table: "ImportLayouts");

            migrationBuilder.DropColumn(
                name: "LastModifiedBy",
                table: "ImportLayouts");

            migrationBuilder.DropColumn(
                name: "Created",
                table: "ImportFields");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "ImportFields");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "ImportFields");

            migrationBuilder.DropColumn(
                name: "IsLocked",
                table: "ImportFields");

            migrationBuilder.DropColumn(
                name: "IsRemoved",
                table: "ImportFields");

            migrationBuilder.DropColumn(
                name: "LastModified",
                table: "ImportFields");

            migrationBuilder.DropColumn(
                name: "LastModifiedBy",
                table: "ImportFields");

            migrationBuilder.DropColumn(
                name: "Created",
                table: "ImpactScopes");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "ImpactScopes");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "ImpactScopes");

            migrationBuilder.DropColumn(
                name: "IsLocked",
                table: "ImpactScopes");

            migrationBuilder.DropColumn(
                name: "IsRemoved",
                table: "ImpactScopes");

            migrationBuilder.DropColumn(
                name: "LastModified",
                table: "ImpactScopes");

            migrationBuilder.DropColumn(
                name: "LastModifiedBy",
                table: "ImpactScopes");

            migrationBuilder.DropColumn(
                name: "Created",
                table: "Impacts");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "Impacts");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "Impacts");

            migrationBuilder.DropColumn(
                name: "IsLocked",
                table: "Impacts");

            migrationBuilder.DropColumn(
                name: "IsRemoved",
                table: "Impacts");

            migrationBuilder.DropColumn(
                name: "LastModified",
                table: "Impacts");

            migrationBuilder.DropColumn(
                name: "LastModifiedBy",
                table: "Impacts");

            migrationBuilder.DropColumn(
                name: "Created",
                table: "IdentificationManagementComments");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "IdentificationManagementComments");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "IdentificationManagementComments");

            migrationBuilder.DropColumn(
                name: "IsLocked",
                table: "IdentificationManagementComments");

            migrationBuilder.DropColumn(
                name: "IsRemoved",
                table: "IdentificationManagementComments");

            migrationBuilder.DropColumn(
                name: "LastModified",
                table: "IdentificationManagementComments");

            migrationBuilder.DropColumn(
                name: "LastModifiedBy",
                table: "IdentificationManagementComments");

            migrationBuilder.DropColumn(
                name: "Created",
                table: "IdentificationControlComments");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "IdentificationControlComments");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "IdentificationControlComments");

            migrationBuilder.DropColumn(
                name: "IsLocked",
                table: "IdentificationControlComments");

            migrationBuilder.DropColumn(
                name: "IsRemoved",
                table: "IdentificationControlComments");

            migrationBuilder.DropColumn(
                name: "LastModified",
                table: "IdentificationControlComments");

            migrationBuilder.DropColumn(
                name: "LastModifiedBy",
                table: "IdentificationControlComments");

            migrationBuilder.DropColumn(
                name: "Created",
                table: "HazardTypes");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "HazardTypes");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "HazardTypes");

            migrationBuilder.DropColumn(
                name: "IsLocked",
                table: "HazardTypes");

            migrationBuilder.DropColumn(
                name: "IsRemoved",
                table: "HazardTypes");

            migrationBuilder.DropColumn(
                name: "LastModified",
                table: "HazardTypes");

            migrationBuilder.DropColumn(
                name: "LastModifiedBy",
                table: "HazardTypes");

            migrationBuilder.DropColumn(
                name: "Created",
                table: "FormDefinitions");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "FormDefinitions");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "FormDefinitions");

            migrationBuilder.DropColumn(
                name: "IsLocked",
                table: "FormDefinitions");

            migrationBuilder.DropColumn(
                name: "IsRemoved",
                table: "FormDefinitions");

            migrationBuilder.DropColumn(
                name: "LastModified",
                table: "FormDefinitions");

            migrationBuilder.DropColumn(
                name: "LastModifiedBy",
                table: "FormDefinitions");

            migrationBuilder.DropColumn(
                name: "Created",
                table: "EnvironmentalTemplateUnits");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "EnvironmentalTemplateUnits");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "EnvironmentalTemplateUnits");

            migrationBuilder.DropColumn(
                name: "IsLocked",
                table: "EnvironmentalTemplateUnits");

            migrationBuilder.DropColumn(
                name: "IsRemoved",
                table: "EnvironmentalTemplateUnits");

            migrationBuilder.DropColumn(
                name: "LastModified",
                table: "EnvironmentalTemplateUnits");

            migrationBuilder.DropColumn(
                name: "LastModifiedBy",
                table: "EnvironmentalTemplateUnits");

            migrationBuilder.DropColumn(
                name: "Created",
                table: "EnvironmentalTemplateAspects");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "EnvironmentalTemplateAspects");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "EnvironmentalTemplateAspects");

            migrationBuilder.DropColumn(
                name: "IsLocked",
                table: "EnvironmentalTemplateAspects");

            migrationBuilder.DropColumn(
                name: "IsRemoved",
                table: "EnvironmentalTemplateAspects");

            migrationBuilder.DropColumn(
                name: "LastModified",
                table: "EnvironmentalTemplateAspects");

            migrationBuilder.DropColumn(
                name: "LastModifiedBy",
                table: "EnvironmentalTemplateAspects");

            migrationBuilder.DropColumn(
                name: "Created",
                table: "EnvironmentalTemplateActivities");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "EnvironmentalTemplateActivities");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "EnvironmentalTemplateActivities");

            migrationBuilder.DropColumn(
                name: "IsLocked",
                table: "EnvironmentalTemplateActivities");

            migrationBuilder.DropColumn(
                name: "IsRemoved",
                table: "EnvironmentalTemplateActivities");

            migrationBuilder.DropColumn(
                name: "LastModified",
                table: "EnvironmentalTemplateActivities");

            migrationBuilder.DropColumn(
                name: "LastModifiedBy",
                table: "EnvironmentalTemplateActivities");

            migrationBuilder.DropColumn(
                name: "Created",
                table: "EnvironmentalParameters");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "EnvironmentalParameters");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "EnvironmentalParameters");

            migrationBuilder.DropColumn(
                name: "IsLocked",
                table: "EnvironmentalParameters");

            migrationBuilder.DropColumn(
                name: "IsRemoved",
                table: "EnvironmentalParameters");

            migrationBuilder.DropColumn(
                name: "LastModified",
                table: "EnvironmentalParameters");

            migrationBuilder.DropColumn(
                name: "LastModifiedBy",
                table: "EnvironmentalParameters");

            migrationBuilder.DropColumn(
                name: "Created",
                table: "EnvironmentalMeasurements");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "EnvironmentalMeasurements");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "EnvironmentalMeasurements");

            migrationBuilder.DropColumn(
                name: "IsLocked",
                table: "EnvironmentalMeasurements");

            migrationBuilder.DropColumn(
                name: "IsRemoved",
                table: "EnvironmentalMeasurements");

            migrationBuilder.DropColumn(
                name: "LastModified",
                table: "EnvironmentalMeasurements");

            migrationBuilder.DropColumn(
                name: "LastModifiedBy",
                table: "EnvironmentalMeasurements");

            migrationBuilder.DropColumn(
                name: "Created",
                table: "EnvironmentalEffects");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "EnvironmentalEffects");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "EnvironmentalEffects");

            migrationBuilder.DropColumn(
                name: "IsLocked",
                table: "EnvironmentalEffects");

            migrationBuilder.DropColumn(
                name: "IsRemoved",
                table: "EnvironmentalEffects");

            migrationBuilder.DropColumn(
                name: "LastModified",
                table: "EnvironmentalEffects");

            migrationBuilder.DropColumn(
                name: "LastModifiedBy",
                table: "EnvironmentalEffects");

            migrationBuilder.DropColumn(
                name: "Created",
                table: "EnvironmentalEffectLinks");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "EnvironmentalEffectLinks");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "EnvironmentalEffectLinks");

            migrationBuilder.DropColumn(
                name: "IsLocked",
                table: "EnvironmentalEffectLinks");

            migrationBuilder.DropColumn(
                name: "IsRemoved",
                table: "EnvironmentalEffectLinks");

            migrationBuilder.DropColumn(
                name: "LastModified",
                table: "EnvironmentalEffectLinks");

            migrationBuilder.DropColumn(
                name: "LastModifiedBy",
                table: "EnvironmentalEffectLinks");

            migrationBuilder.DropColumn(
                name: "Created",
                table: "EnvironmentalAssessments");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "EnvironmentalAssessments");

            migrationBuilder.DropColumn(
                name: "IsLocked",
                table: "EnvironmentalAssessments");

            migrationBuilder.DropColumn(
                name: "IsRemoved",
                table: "EnvironmentalAssessments");

            migrationBuilder.DropColumn(
                name: "LastModified",
                table: "EnvironmentalAssessments");

            migrationBuilder.DropColumn(
                name: "LastModifiedBy",
                table: "EnvironmentalAssessments");

            migrationBuilder.DropColumn(
                name: "Created",
                table: "EnvironmentalAssessmentDetails");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "EnvironmentalAssessmentDetails");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "EnvironmentalAssessmentDetails");

            migrationBuilder.DropColumn(
                name: "IsLocked",
                table: "EnvironmentalAssessmentDetails");

            migrationBuilder.DropColumn(
                name: "IsRemoved",
                table: "EnvironmentalAssessmentDetails");

            migrationBuilder.DropColumn(
                name: "LastModified",
                table: "EnvironmentalAssessmentDetails");

            migrationBuilder.DropColumn(
                name: "LastModifiedBy",
                table: "EnvironmentalAssessmentDetails");

            migrationBuilder.DropColumn(
                name: "Created",
                table: "EnvironmentalAspects");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "EnvironmentalAspects");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "EnvironmentalAspects");

            migrationBuilder.DropColumn(
                name: "IsLocked",
                table: "EnvironmentalAspects");

            migrationBuilder.DropColumn(
                name: "IsRemoved",
                table: "EnvironmentalAspects");

            migrationBuilder.DropColumn(
                name: "LastModified",
                table: "EnvironmentalAspects");

            migrationBuilder.DropColumn(
                name: "LastModifiedBy",
                table: "EnvironmentalAspects");

            migrationBuilder.DropColumn(
                name: "Created",
                table: "EnvironmentalAspectDefaults");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "EnvironmentalAspectDefaults");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "EnvironmentalAspectDefaults");

            migrationBuilder.DropColumn(
                name: "IsLocked",
                table: "EnvironmentalAspectDefaults");

            migrationBuilder.DropColumn(
                name: "IsRemoved",
                table: "EnvironmentalAspectDefaults");

            migrationBuilder.DropColumn(
                name: "LastModified",
                table: "EnvironmentalAspectDefaults");

            migrationBuilder.DropColumn(
                name: "LastModifiedBy",
                table: "EnvironmentalAspectDefaults");

            migrationBuilder.DropColumn(
                name: "Created",
                table: "EnvironmentalActivities");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "EnvironmentalActivities");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "EnvironmentalActivities");

            migrationBuilder.DropColumn(
                name: "IsLocked",
                table: "EnvironmentalActivities");

            migrationBuilder.DropColumn(
                name: "IsRemoved",
                table: "EnvironmentalActivities");

            migrationBuilder.DropColumn(
                name: "LastModified",
                table: "EnvironmentalActivities");

            migrationBuilder.DropColumn(
                name: "LastModifiedBy",
                table: "EnvironmentalActivities");

            migrationBuilder.DropColumn(
                name: "Created",
                table: "Durations");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "Durations");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "Durations");

            migrationBuilder.DropColumn(
                name: "IsLocked",
                table: "Durations");

            migrationBuilder.DropColumn(
                name: "IsRemoved",
                table: "Durations");

            migrationBuilder.DropColumn(
                name: "LastModified",
                table: "Durations");

            migrationBuilder.DropColumn(
                name: "LastModifiedBy",
                table: "Durations");

            migrationBuilder.DropColumn(
                name: "Created",
                table: "DominoEffects");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "DominoEffects");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "DominoEffects");

            migrationBuilder.DropColumn(
                name: "IsLocked",
                table: "DominoEffects");

            migrationBuilder.DropColumn(
                name: "IsRemoved",
                table: "DominoEffects");

            migrationBuilder.DropColumn(
                name: "LastModified",
                table: "DominoEffects");

            migrationBuilder.DropColumn(
                name: "LastModifiedBy",
                table: "DominoEffects");

            migrationBuilder.DropColumn(
                name: "Created",
                table: "ControlHeaders");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "ControlHeaders");

            migrationBuilder.DropColumn(
                name: "IsLocked",
                table: "ControlHeaders");

            migrationBuilder.DropColumn(
                name: "IsRemoved",
                table: "ControlHeaders");

            migrationBuilder.DropColumn(
                name: "LastModified",
                table: "ControlHeaders");

            migrationBuilder.DropColumn(
                name: "LastModifiedBy",
                table: "ControlHeaders");

            migrationBuilder.DropColumn(
                name: "Created",
                table: "ControlDetails");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "ControlDetails");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "ControlDetails");

            migrationBuilder.DropColumn(
                name: "IsLocked",
                table: "ControlDetails");

            migrationBuilder.DropColumn(
                name: "IsRemoved",
                table: "ControlDetails");

            migrationBuilder.DropColumn(
                name: "LastModified",
                table: "ControlDetails");

            migrationBuilder.DropColumn(
                name: "LastModifiedBy",
                table: "ControlDetails");

            migrationBuilder.DropColumn(
                name: "Created",
                table: "Complexities");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "Complexities");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "Complexities");

            migrationBuilder.DropColumn(
                name: "IsLocked",
                table: "Complexities");

            migrationBuilder.DropColumn(
                name: "IsRemoved",
                table: "Complexities");

            migrationBuilder.DropColumn(
                name: "LastModified",
                table: "Complexities");

            migrationBuilder.DropColumn(
                name: "LastModifiedBy",
                table: "Complexities");

            migrationBuilder.DropColumn(
                name: "Created",
                table: "Compatibilities");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "Compatibilities");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "Compatibilities");

            migrationBuilder.DropColumn(
                name: "IsLocked",
                table: "Compatibilities");

            migrationBuilder.DropColumn(
                name: "IsRemoved",
                table: "Compatibilities");

            migrationBuilder.DropColumn(
                name: "LastModified",
                table: "Compatibilities");

            migrationBuilder.DropColumn(
                name: "LastModifiedBy",
                table: "Compatibilities");

            migrationBuilder.DropColumn(
                name: "Created",
                table: "Approaches");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "Approaches");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "Approaches");

            migrationBuilder.DropColumn(
                name: "IsLocked",
                table: "Approaches");

            migrationBuilder.DropColumn(
                name: "IsRemoved",
                table: "Approaches");

            migrationBuilder.DropColumn(
                name: "LastModified",
                table: "Approaches");

            migrationBuilder.DropColumn(
                name: "LastModifiedBy",
                table: "Approaches");


            migrationBuilder.RenameColumn(
                name: "CreatedBy",
                table: "Ventures",
                newName: "CreatedByUserGuid");

            migrationBuilder.RenameColumn(
                name: "CreatedBy",
                table: "VenturePositiveFactors",
                newName: "CreatedByUserGuid");

            migrationBuilder.RenameColumn(
                name: "CreatedBy",
                table: "VentureMerges",
                newName: "CreatedByUserGuid");

            migrationBuilder.RenameColumn(
                name: "CreatedBy",
                table: "VentureControls",
                newName: "CreatedByUserGuid");

            migrationBuilder.RenameColumn(
                name: "CreatedBy",
                table: "VentureAnalyses",
                newName: "CreatedByUserGuid");

            migrationBuilder.RenameColumn(
                name: "CreatedBy",
                table: "RiskRecords",
                newName: "CreatedByUserGuid");

            migrationBuilder.RenameColumn(
                name: "CreatedBy",
                table: "RiskIdentifications",
                newName: "CreatedByUserGuid");

            migrationBuilder.RenameColumn(
                name: "CreatedBy",
                table: "RiskHeaders",
                newName: "CreatedByUserGuid");

            migrationBuilder.RenameColumn(
                name: "CreatedBy",
                table: "RiskConversions",
                newName: "CreatedByUserGuid");

            migrationBuilder.RenameColumn(
                name: "CreatedBy",
                table: "RiskAnalysisLogs",
                newName: "CreatedByUserGuid");

            migrationBuilder.RenameColumn(
                name: "CreatedBy",
                table: "RiskAnalyses",
                newName: "CreatedByUserGuid");

            migrationBuilder.RenameColumn(
                name: "CreatedBy",
                table: "JobHazards",
                newName: "CreatedByUserGuid");

            migrationBuilder.RenameColumn(
                name: "CreatedBy",
                table: "JobHazardFactors",
                newName: "CreatedByUserGuid");

            migrationBuilder.RenameColumn(
                name: "CreatedBy",
                table: "JobHazardAnalyses",
                newName: "CreatedByUserGuid");

            migrationBuilder.RenameColumn(
                name: "CreatedBy",
                table: "EnvironmentalAssessments",
                newName: "CreatedByUserGuid");

            migrationBuilder.RenameColumn(
                name: "CreatedBy",
                table: "ControlHeaders",
                newName: "CreatedByUserGuid");

            migrationBuilder.AlterColumn<Guid>(
                name: "CreatedByUserGuid",
                table: "Ventures",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AlterColumn<Guid>(
                name: "CreatedByUserGuid",
                table: "VenturePositiveFactors",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AlterColumn<Guid>(
                name: "CreatedByUserGuid",
                table: "VentureMerges",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AlterColumn<Guid>(
                name: "CreatedByUserGuid",
                table: "VentureControls",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AlterColumn<Guid>(
                name: "CreatedByUserGuid",
                table: "VentureAnalyses",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AlterColumn<Guid>(
                name: "CreatedByUserGuid",
                table: "RiskRecords",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AlterColumn<Guid>(
                name: "CreatedByUserGuid",
                table: "RiskIdentifications",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AlterColumn<Guid>(
                name: "CreatedByUserGuid",
                table: "RiskHeaders",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AlterColumn<Guid>(
                name: "CreatedByUserGuid",
                table: "RiskConversions",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AlterColumn<Guid>(
                name: "CreatedByUserGuid",
                table: "RiskAnalysisLogs",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AlterColumn<Guid>(
                name: "CreatedByUserGuid",
                table: "RiskAnalyses",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AlterColumn<Guid>(
                name: "CreatedByUserGuid",
                table: "JobHazards",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AlterColumn<Guid>(
                name: "CreatedByUserGuid",
                table: "JobHazardFactors",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AlterColumn<Guid>(
                name: "CreatedByUserGuid",
                table: "JobHazardAnalyses",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AlterColumn<Guid>(
                name: "CreatedByUserGuid",
                table: "EnvironmentalAssessments",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AlterColumn<Guid>(
                name: "CreatedByUserGuid",
                table: "ControlHeaders",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

        }
    }
}
