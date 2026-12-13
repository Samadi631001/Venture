using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RiskManagement.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class CompleteRiskTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "archive");

            migrationBuilder.AddColumn<int>(
                name: "LegacyPersonnelId",
                table: "RiskType",
                type: "int",
                nullable: true);

            migrationBuilder.AddUniqueConstraint(
                name: "AK_RiskType_PositionGuid_Id",
                table: "RiskType",
                columns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddUniqueConstraint(
                name: "AK_Probability_PositionGuid_Id",
                table: "Probability",
                columns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddUniqueConstraint(
                name: "AK_Consequence_PositionGuid_Id",
                table: "Consequence",
                columns: new[] { "PositionGuid", "Id" });

            migrationBuilder.CreateTable(
                name: "AffectDomain",
                columns: table => new
                {
                    AffectDomainId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Score = table.Column<int>(type: "int", nullable: true),
                    VentureType = table.Column<short>(type: "smallint", nullable: true),
                    PositionGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Revision = table.Column<long>(type: "bigint", nullable: false),
                    LegacyId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AffectDomain", x => x.AffectDomainId);
                    table.UniqueConstraint("AK_AffectDomain_PositionGuid_AffectDomainId", x => new { x.PositionGuid, x.AffectDomainId });
                });

            migrationBuilder.CreateTable(
                name: "Approach",
                columns: table => new
                {
                    Approach_Pkey = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Approach_Desc = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Approach_pType = table.Column<short>(type: "smallint", nullable: true),
                    PositionGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Revision = table.Column<long>(type: "bigint", nullable: false),
                    LegacyId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Approach", x => x.Approach_Pkey);
                    table.UniqueConstraint("AK_Approach_PositionGuid_Approach_Pkey", x => new { x.PositionGuid, x.Approach_Pkey });
                });

            migrationBuilder.CreateTable(
                name: "BookInfoHdr",
                columns: table => new
                {
                    BookInfoHdr_Pkey = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BookInfoHdr_DateEdit = table.Column<string>(type: "varchar(10)", unicode: false, maxLength: 10, nullable: true),
                    BookInfoHdr_Desc = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Preparator_Fkey = table.Column<int>(type: "int", nullable: true),
                    Approved_Fkey = table.Column<int>(type: "int", nullable: true),
                    Authorized_Fkey = table.Column<int>(type: "int", nullable: true),
                    BookInfoHdr_Number = table.Column<string>(type: "varchar(15)", unicode: false, maxLength: 15, nullable: true),
                    BookInfoHdr_Date = table.Column<string>(type: "char(10)", unicode: false, fixedLength: true, maxLength: 10, nullable: true),
                    BookInfoHdr_Iso = table.Column<string>(type: "varchar(10)", unicode: false, maxLength: 10, nullable: true),
                    Personeli_Fkey = table.Column<int>(type: "int", nullable: true),
                    PositionGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Revision = table.Column<long>(type: "bigint", nullable: false),
                    LegacyId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BookInfoHdr", x => x.BookInfoHdr_Pkey);
                    table.UniqueConstraint("AK_BookInfoHdr_PositionGuid_BookInfoHdr_Pkey", x => new { x.PositionGuid, x.BookInfoHdr_Pkey });
                });

            migrationBuilder.CreateTable(
                name: "Chemical",
                columns: table => new
                {
                    Chemical_Pkey = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Chemical_PershianDesc = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Chemical_DisplayDoc = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    PositionGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Revision = table.Column<long>(type: "bigint", nullable: false),
                    LegacyId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Chemical", x => x.Chemical_Pkey);
                    table.UniqueConstraint("AK_Chemical_PositionGuid_Chemical_Pkey", x => new { x.PositionGuid, x.Chemical_Pkey });
                });

            migrationBuilder.CreateTable(
                name: "Complexity",
                columns: table => new
                {
                    Complexity_Pkey = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ComplexityDesc = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ComplexityNo = table.Column<int>(type: "int", nullable: true),
                    PositionGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Revision = table.Column<long>(type: "bigint", nullable: false),
                    LegacyId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Complexity", x => x.Complexity_Pkey);
                    table.UniqueConstraint("AK_Complexity_PositionGuid_Complexity_Pkey", x => new { x.PositionGuid, x.Complexity_Pkey });
                });

            migrationBuilder.CreateTable(
                name: "Config",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AdminParam = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    PositionGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Revision = table.Column<long>(type: "bigint", nullable: false),
                    LegacyId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Config", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ConfigDisplay",
                columns: table => new
                {
                    ConfigDisplay_Pkey = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    User_Fkey = table.Column<int>(type: "int", nullable: true),
                    ImagePath = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    StyleIndex = table.Column<short>(type: "smallint", nullable: true),
                    SystemId = table.Column<int>(type: "int", nullable: true),
                    PositionGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Revision = table.Column<long>(type: "bigint", nullable: false),
                    LegacyId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConfigDisplay", x => x.ConfigDisplay_Pkey);
                });

            migrationBuilder.CreateTable(
                name: "DocParagraph",
                columns: table => new
                {
                    DocParagraph_Pkey = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DocParagraph_Desc = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    PositionGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Revision = table.Column<long>(type: "bigint", nullable: false),
                    LegacyId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DocParagraph", x => x.DocParagraph_Pkey);
                });

            migrationBuilder.CreateTable(
                name: "DominoAffect",
                columns: table => new
                {
                    DominoAffectId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Score = table.Column<int>(type: "int", nullable: true),
                    VentureType = table.Column<short>(type: "smallint", nullable: true),
                    PositionGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Revision = table.Column<long>(type: "bigint", nullable: false),
                    LegacyId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DominoAffect", x => x.DominoAffectId);
                    table.UniqueConstraint("AK_DominoAffect_PositionGuid_DominoAffectId", x => new { x.PositionGuid, x.DominoAffectId });
                });

            migrationBuilder.CreateTable(
                name: "Durance",
                columns: table => new
                {
                    Durance_Pkey = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DuranceDesc = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    DuranceNo = table.Column<int>(type: "int", nullable: true),
                    VentureType = table.Column<short>(type: "smallint", nullable: true),
                    PositionGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Revision = table.Column<long>(type: "bigint", nullable: false),
                    LegacyId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Durance", x => x.Durance_Pkey);
                    table.UniqueConstraint("AK_Durance_PositionGuid_Durance_Pkey", x => new { x.PositionGuid, x.Durance_Pkey });
                });

            migrationBuilder.CreateTable(
                name: "EnvActivity",
                columns: table => new
                {
                    EnvActivity_Pkey = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EnvActivity_Desc = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    EnvActivity_Exception = table.Column<bool>(type: "bit", nullable: true),
                    EnvActivity_Ptype = table.Column<short>(type: "smallint", nullable: true),
                    PositionGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Revision = table.Column<long>(type: "bigint", nullable: false),
                    LegacyId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EnvActivity", x => x.EnvActivity_Pkey);
                    table.UniqueConstraint("AK_EnvActivity_PositionGuid_EnvActivity_Pkey", x => new { x.PositionGuid, x.EnvActivity_Pkey });
                });

            migrationBuilder.CreateTable(
                name: "EnvEffects",
                columns: table => new
                {
                    EnvEffects_Pkey = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EnvEffects_Desc = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    EnvEffects_Ptype = table.Column<short>(type: "smallint", nullable: false, defaultValue: (short)0),
                    PositionGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Revision = table.Column<long>(type: "bigint", nullable: false),
                    LegacyId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EnvEffects", x => x.EnvEffects_Pkey);
                });

            migrationBuilder.CreateTable(
                name: "EnvFeature",
                columns: table => new
                {
                    EnvFeature_Pkey = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EnvFeature_Desc = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    EnvFeature_PType = table.Column<short>(type: "smallint", nullable: false, defaultValue: (short)0),
                    PositionGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Revision = table.Column<long>(type: "bigint", nullable: false),
                    LegacyId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EnvFeature", x => x.EnvFeature_Pkey);
                });

            migrationBuilder.CreateTable(
                name: "EnvFeatureAndEffectsHdr",
                columns: table => new
                {
                    EnvFeatureAndEffectsHdr_Pkey = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EnvFeatureAndEffectsHdr_Date = table.Column<string>(type: "varchar(10)", unicode: false, maxLength: 10, nullable: true),
                    EnvFeatureAndEffectsHdr_Year = table.Column<int>(type: "int", nullable: true),
                    User_Fkey = table.Column<int>(type: "int", nullable: true),
                    ProcessLevel_Fkey = table.Column<int>(type: "int", nullable: true),
                    Office_Fkey = table.Column<int>(type: "int", nullable: true),
                    EnvFeatureAndEffectsHdr_Ptype = table.Column<short>(type: "smallint", nullable: false, defaultValue: (short)0),
                    TypeSend = table.Column<short>(type: "smallint", nullable: true),
                    FormNumber = table.Column<string>(type: "varchar(10)", unicode: false, maxLength: 10, nullable: true),
                    PositionGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Revision = table.Column<long>(type: "bigint", nullable: false),
                    LegacyId = table.Column<int>(type: "int", nullable: true),
                    UnitGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EnvFeatureAndEffectsHdr", x => x.EnvFeatureAndEffectsHdr_Pkey);
                    table.UniqueConstraint("AK_EnvFeatureAndEffectsHdr_PositionGuid_EnvFeatureAndEffectsHdr_Pkey", x => new { x.PositionGuid, x.EnvFeatureAndEffectsHdr_Pkey });
                });

            migrationBuilder.CreateTable(
                name: "EnvFeatureDefault",
                columns: table => new
                {
                    EnvFeatureDefault_Pkey = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EnvFeatureDefault_Value = table.Column<double>(type: "float", nullable: true),
                    EnvFeatureDefault_StartDate = table.Column<string>(type: "char(4)", unicode: false, fixedLength: true, maxLength: 4, nullable: true),
                    EnvFeatureDefault_EndDate = table.Column<string>(type: "char(4)", unicode: false, fixedLength: true, maxLength: 4, nullable: true),
                    EnvFeatureDefault_Series = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: true),
                    PositionGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Revision = table.Column<long>(type: "bigint", nullable: false),
                    LegacyId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EnvFeatureDefault", x => x.EnvFeatureDefault_Pkey);
                });

            migrationBuilder.CreateTable(
                name: "EnvTemplateOffice",
                columns: table => new
                {
                    EnvTemplateOffice_Pkey = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Office_Fkey = table.Column<int>(type: "int", nullable: true),
                    EnvTemplateOffice_Ptype = table.Column<short>(type: "smallint", nullable: false, defaultValue: (short)0),
                    PositionGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Revision = table.Column<long>(type: "bigint", nullable: false),
                    LegacyId = table.Column<int>(type: "int", nullable: true),
                    UnitGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EnvTemplateOffice", x => x.EnvTemplateOffice_Pkey);
                    table.UniqueConstraint("AK_EnvTemplateOffice_PositionGuid_EnvTemplateOffice_Pkey", x => new { x.PositionGuid, x.EnvTemplateOffice_Pkey });
                });

            migrationBuilder.CreateTable(
                name: "ExcelDomino",
                schema: "archive",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VentureAnalize_Pkey = table.Column<double>(type: "float", nullable: true),
                    AffectDomainScore = table.Column<double>(type: "float", nullable: true),
                    DominoAffectScore = table.Column<double>(type: "float", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExcelDomino", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "FlwProcessBox",
                columns: table => new
                {
                    FlwProcessBox_Pkey = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FlwProcessBox_Desc1 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    FlwProcessBox_Desc2 = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    PositionGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Revision = table.Column<long>(type: "bigint", nullable: false),
                    LegacyId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FlwProcessBox", x => x.FlwProcessBox_Pkey);
                    table.UniqueConstraint("AK_FlwProcessBox_PositionGuid_FlwProcessBox_Pkey", x => new { x.PositionGuid, x.FlwProcessBox_Pkey });
                });

            migrationBuilder.CreateTable(
                name: "HazarsType",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    PositionGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Revision = table.Column<long>(type: "bigint", nullable: false),
                    LegacyId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HazarsType", x => x.Id);
                    table.UniqueConstraint("AK_HazarsType_PositionGuid_Id", x => new { x.PositionGuid, x.Id });
                });

            migrationBuilder.CreateTable(
                name: "HdrStructure",
                columns: table => new
                {
                    HdrStructure_Pkey = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HdrStructure_Desc = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    HdrStructure_Seprator = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    HdrStructure_FileType = table.Column<short>(type: "smallint", nullable: true),
                    PositionGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Revision = table.Column<long>(type: "bigint", nullable: false),
                    LegacyId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HdrStructure", x => x.HdrStructure_Pkey);
                    table.UniqueConstraint("AK_HdrStructure_PositionGuid_HdrStructure_Pkey", x => new { x.PositionGuid, x.HdrStructure_Pkey });
                });

            migrationBuilder.CreateTable(
                name: "Imediacy",
                columns: table => new
                {
                    Imediacy_Pkey = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ImediacyDesc = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ImediacyNo = table.Column<int>(type: "int", nullable: true),
                    VentureType = table.Column<short>(type: "smallint", nullable: true),
                    PositionGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Revision = table.Column<long>(type: "bigint", nullable: false),
                    LegacyId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Imediacy", x => x.Imediacy_Pkey);
                    table.UniqueConstraint("AK_Imediacy_PositionGuid_Imediacy_Pkey", x => new { x.PositionGuid, x.Imediacy_Pkey });
                });

            migrationBuilder.CreateTable(
                name: "Impact",
                columns: table => new
                {
                    Impact_Pkey = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Impact_Desc = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    PositionGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Revision = table.Column<long>(type: "bigint", nullable: false),
                    LegacyId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Impact", x => x.Impact_Pkey);
                    table.UniqueConstraint("AK_Impact_PositionGuid_Impact_Pkey", x => new { x.PositionGuid, x.Impact_Pkey });
                });

            migrationBuilder.CreateTable(
                name: "JobHazardsPeriod",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StartDate = table.Column<string>(type: "char(10)", unicode: false, fixedLength: true, maxLength: 10, nullable: true),
                    EndDate = table.Column<string>(type: "char(10)", unicode: false, fixedLength: true, maxLength: 10, nullable: true),
                    ClosePeriod = table.Column<bool>(type: "bit", nullable: true),
                    PeriodDesc = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    IsDisplay = table.Column<bool>(type: "bit", nullable: true),
                    JobHazardsPeriodId = table.Column<int>(type: "int", nullable: true),
                    PositionGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Revision = table.Column<long>(type: "bigint", nullable: false),
                    LegacyId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JobHazardsPeriod", x => x.Id);
                    table.UniqueConstraint("AK_JobHazardsPeriod_PositionGuid_Id", x => new { x.PositionGuid, x.Id });
                });

            migrationBuilder.CreateTable(
                name: "JY$",
                schema: "archive",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TypID = table.Column<double>(type: "float", nullable: true),
                    TypDesc = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Comment1 = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Comment2 = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JY$", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ParameterFeatureEffects",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Parent = table.Column<int>(type: "int", nullable: true),
                    LevelNo = table.Column<int>(type: "int", nullable: true),
                    Code = table.Column<int>(type: "int", nullable: true),
                    IsLastLevel = table.Column<bool>(type: "bit", nullable: true),
                    Title = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Score = table.Column<double>(type: "float", nullable: true),
                    TotalCode = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    PollutantTitle = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    MeasuringUnit = table.Column<string>(type: "varchar(25)", unicode: false, maxLength: 25, nullable: true),
                    AcceptableLimit = table.Column<string>(type: "varchar(10)", unicode: false, maxLength: 10, nullable: true),
                    PositionGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Revision = table.Column<long>(type: "bigint", nullable: false),
                    LegacyId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ParameterFeatureEffects", x => x.Id);
                    table.UniqueConstraint("AK_ParameterFeatureEffects_PositionGuid_Id", x => new { x.PositionGuid, x.Id });
                });

            migrationBuilder.CreateTable(
                name: "PersConvert",
                schema: "archive",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PersOld_No = table.Column<int>(type: "int", nullable: true),
                    PersNew_No = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PersConvert", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PersonelJob",
                schema: "archive",
                columns: table => new
                {
                    PersonelJob_Pkey = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Personel_Fkey = table.Column<int>(type: "int", nullable: true),
                    Jobs_Fkey = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PersonelJob", x => x.PersonelJob_Pkey);
                });

            migrationBuilder.CreateTable(
                name: "RelationPersVenture",
                columns: table => new
                {
                    RelationPersVenture_Pkey = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Personeli_Fkey = table.Column<int>(type: "int", nullable: true),
                    PositionGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Revision = table.Column<long>(type: "bigint", nullable: false),
                    LegacyId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RelationPersVenture", x => x.RelationPersVenture_Pkey);
                    table.UniqueConstraint("AK_RelationPersVenture_PositionGuid_RelationPersVenture_Pkey", x => new { x.PositionGuid, x.RelationPersVenture_Pkey });
                });

            migrationBuilder.CreateTable(
                name: "RiskForms",
                columns: table => new
                {
                    RiskForms_Pkey = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RiskForms_Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    PositionGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Revision = table.Column<long>(type: "bigint", nullable: false),
                    LegacyId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RiskForms", x => x.RiskForms_Pkey);
                    table.UniqueConstraint("AK_RiskForms_PositionGuid_RiskForms_Pkey", x => new { x.PositionGuid, x.RiskForms_Pkey });
                });

            migrationBuilder.CreateTable(
                name: "RiskTypeInside",
                columns: table => new
                {
                    RiskTypeInside_Pkey = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RiskTypeInside_Desc = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    RiskTypeInside_Type = table.Column<short>(type: "smallint", nullable: true),
                    RiskGroupName = table.Column<string>(type: "nchar(40)", fixedLength: true, maxLength: 40, nullable: true),
                    RiskTypeInside_Comment1 = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    RiskTypeInside_Comment2 = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    PositionGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Revision = table.Column<long>(type: "bigint", nullable: false),
                    LegacyId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RiskTypeInside", x => x.RiskTypeInside_Pkey);
                    table.UniqueConstraint("AK_RiskTypeInside_PositionGuid_RiskTypeInside_Pkey", x => new { x.PositionGuid, x.RiskTypeInside_Pkey });
                });

            migrationBuilder.CreateTable(
                name: "Signature",
                schema: "archive",
                columns: table => new
                {
                    PK_Signature = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FK_PersNov = table.Column<int>(type: "int", nullable: true),
                    Picture = table.Column<byte[]>(type: "varbinary(max)", nullable: true),
                    Picture2 = table.Column<byte[]>(type: "varbinary(max)", nullable: true),
                    Fk_IDPerson = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Signature", x => x.PK_Signature);
                });

            migrationBuilder.CreateTable(
                name: "StraImpactItem",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Score = table.Column<int>(type: "int", nullable: true),
                    PositionGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Revision = table.Column<long>(type: "bigint", nullable: false),
                    LegacyId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StraImpactItem", x => x.Id);
                    table.UniqueConstraint("AK_StraImpactItem_PositionGuid_Id", x => new { x.PositionGuid, x.Id });
                });

            migrationBuilder.CreateTable(
                name: "Strategies",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LatinName = table.Column<string>(type: "varchar(4)", unicode: false, maxLength: 4, nullable: true),
                    Title = table.Column<string>(type: "nvarchar(70)", maxLength: 70, nullable: true),
                    QSPM_Score = table.Column<int>(type: "int", nullable: true),
                    PositionGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Revision = table.Column<long>(type: "bigint", nullable: false),
                    LegacyId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Strategies", x => x.Id);
                    table.UniqueConstraint("AK_Strategies_PositionGuid_Id", x => new { x.PositionGuid, x.Id });
                });

            migrationBuilder.CreateTable(
                name: "SYSTEM20",
                schema: "archive",
                columns: table => new
                {
                    GP_PKey = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GP_Title = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    GP_Access = table.Column<string>(type: "varchar(max)", unicode: false, nullable: true),
                    GP_TYPE = table.Column<short>(type: "smallint", nullable: true),
                    SystemId = table.Column<int>(type: "int", nullable: true),
                    StrProcBox = table.Column<string>(type: "varchar(400)", unicode: false, maxLength: 400, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SYSTEM20", x => x.GP_PKey);
                });

            migrationBuilder.CreateTable(
                name: "SYSTEM21",
                schema: "archive",
                columns: table => new
                {
                    PKey = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GP_FKey = table.Column<int>(type: "int", nullable: false),
                    Fk_Personeli = table.Column<int>(type: "int", nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    GroupWorkId = table.Column<short>(type: "smallint", nullable: true),
                    Gp_AccessForm = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    StrProcBoxPersen = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SYSTEM21", x => x.PKey);
                });

            migrationBuilder.CreateTable(
                name: "System25",
                schema: "archive",
                columns: table => new
                {
                    System25_Pkey = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SystemId = table.Column<int>(type: "int", nullable: true, defaultValue: 0),
                    IdReport = table.Column<int>(type: "int", nullable: true, defaultValue: 0),
                    StrReport = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    RadifReport = table.Column<int>(type: "int", nullable: true, defaultValue: 0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_System25", x => x.System25_Pkey);
                });

            migrationBuilder.CreateTable(
                name: "SYSTEM4",
                schema: "archive",
                columns: table => new
                {
                    pk_file = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pk_no = table.Column<int>(type: "int", nullable: false),
                    RADIF = table.Column<short>(type: "smallint", nullable: true),
                    parent = table.Column<int>(type: "int", nullable: true),
                    explore = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    prog_kind = table.Column<int>(type: "int", nullable: true),
                    secad = table.Column<string>(type: "char(1)", unicode: false, fixedLength: true, maxLength: 1, nullable: true),
                    flag = table.Column<short>(type: "smallint", nullable: true),
                    IsLastLevel = table.Column<bool>(type: "bit", nullable: true),
                    SystemId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SYSTEM4", x => x.pk_file);
                });

            migrationBuilder.CreateTable(
                name: "SYSTEMReport",
                schema: "archive",
                columns: table => new
                {
                    p_key = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    rec_type = table.Column<short>(type: "smallint", nullable: true),
                    parent = table.Column<int>(type: "int", nullable: true),
                    title = table.Column<string>(type: "varchar(300)", unicode: false, maxLength: 300, nullable: true),
                    bank = table.Column<string>(type: "varchar(200)", unicode: false, maxLength: 200, nullable: true),
                    banktype = table.Column<short>(type: "smallint", nullable: true),
                    bankflag = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    paper_size = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    paper_type = table.Column<short>(type: "smallint", nullable: true),
                    rep_kind = table.Column<int>(type: "int", nullable: true),
                    mahdudeh = table.Column<short>(type: "smallint", nullable: true),
                    allform = table.Column<bool>(type: "bit", nullable: true),
                    isgroup = table.Column<short>(type: "smallint", nullable: true),
                    tarbank = table.Column<bool>(type: "bit", nullable: true),
                    report = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    rep_user = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: true),
                    SystemId = table.Column<short>(type: "smallint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SYSTEMReport", x => x.p_key);
                });

            migrationBuilder.CreateTable(
                name: "Tbl_Company",
                schema: "archive",
                columns: table => new
                {
                    PK_CompanyID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CompanyName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Active = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tbl_Company", x => x.PK_CompanyID);
                });

            migrationBuilder.CreateTable(
                name: "Tbl_Office",
                schema: "archive",
                columns: table => new
                {
                    PK_OfficeID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OfficeName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Parent_ID = table.Column<int>(type: "int", nullable: true),
                    Level = table.Column<int>(type: "int", nullable: true),
                    VahedKol = table.Column<int>(type: "int", nullable: true),
                    officenamekol = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tbl_Office", x => x.PK_OfficeID);
                });

            migrationBuilder.CreateTable(
                name: "Tbl_Personel",
                schema: "archive",
                columns: table => new
                {
                    PK_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PersonelNo = table.Column<int>(type: "int", nullable: true),
                    Fname = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: true),
                    Lname = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    FatherName = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: true),
                    BirthDate = table.Column<string>(type: "varchar(10)", unicode: false, maxLength: 10, nullable: true),
                    MeliCode = table.Column<string>(type: "char(10)", unicode: false, fixedLength: true, maxLength: 10, nullable: true),
                    FK_P_EmployKind = table.Column<int>(type: "int", nullable: true),
                    FK_CompanyID = table.Column<int>(type: "int", nullable: true),
                    FK_OfficeID = table.Column<int>(type: "int", nullable: true),
                    FK_MadrakType = table.Column<int>(type: "int", nullable: true),
                    Active = table.Column<bool>(type: "bit", nullable: true),
                    Vahed = table.Column<int>(type: "int", nullable: true),
                    FK_PostID = table.Column<int>(type: "int", nullable: true),
                    Tel1 = table.Column<string>(type: "varchar(10)", unicode: false, maxLength: 10, nullable: true),
                    Tel2 = table.Column<string>(type: "varchar(15)", unicode: false, maxLength: 15, nullable: true),
                    Adress_other = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    FK_Group = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tbl_Personel", x => x.PK_ID);
                });

            migrationBuilder.CreateTable(
                name: "TblDelegatePerson",
                schema: "archive",
                columns: table => new
                {
                    TblDelegatePerson_Pkey = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TblDelegatePerson_pType = table.Column<short>(type: "smallint", nullable: true),
                    TblDelegatePerson_StartDate = table.Column<string>(type: "char(10)", unicode: false, fixedLength: true, maxLength: 10, nullable: true),
                    TblDelegatePerson_EndDate = table.Column<string>(type: "char(10)", unicode: false, fixedLength: true, maxLength: 10, nullable: true),
                    DelegatePersonelID = table.Column<int>(type: "int", nullable: true),
                    CurrentPersonelID = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TblDelegatePerson", x => x.TblDelegatePerson_Pkey);
                });

            migrationBuilder.CreateTable(
                name: "TblDelegatePersonLog",
                schema: "archive",
                columns: table => new
                {
                    TblDelegatePersonLog_Pkey = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TblDelegatePerson_Fkey = table.Column<int>(type: "int", nullable: true),
                    TblDelegatePerson_StartDate = table.Column<string>(type: "char(10)", unicode: false, fixedLength: true, maxLength: 10, nullable: true),
                    TblDelegatePerson_EndDate = table.Column<string>(type: "char(10)", unicode: false, fixedLength: true, maxLength: 10, nullable: true),
                    DelegatePersonelID = table.Column<int>(type: "int", nullable: true),
                    CurrentPersonelID = table.Column<int>(type: "int", nullable: true),
                    ChangeDate = table.Column<string>(type: "char(10)", unicode: false, fixedLength: true, maxLength: 10, nullable: true),
                    ActionChange = table.Column<byte>(type: "tinyint", nullable: true),
                    Personeli_No = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TblDelegatePersonLog", x => x.TblDelegatePersonLog_Pkey);
                });

            migrationBuilder.CreateTable(
                name: "TblForms",
                columns: table => new
                {
                    TblForms_Pkey = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TblForms_Desc = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    PositionGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Revision = table.Column<long>(type: "bigint", nullable: false),
                    LegacyId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TblForms", x => x.TblForms_Pkey);
                    table.UniqueConstraint("AK_TblForms_PositionGuid_TblForms_Pkey", x => new { x.PositionGuid, x.TblForms_Pkey });
                });

            migrationBuilder.CreateTable(
                name: "temp",
                schema: "archive",
                columns: table => new
                {
                    ArchiveRowId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    id = table.Column<int>(type: "int", nullable: true),
                    teamid = table.Column<int>(type: "int", nullable: true),
                    userid = table.Column<int>(type: "int", nullable: true),
                    elementid = table.Column<int>(type: "int", nullable: true),
                    phaseid = table.Column<int>(type: "int", nullable: true),
                    effort = table.Column<decimal>(type: "decimal(10,5)", precision: 10, scale: 5, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_temp", x => x.ArchiveRowId);
                });

            migrationBuilder.CreateTable(
                name: "UserGroupType",
                schema: "archive",
                columns: table => new
                {
                    UserGroupType_Pkey = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserGroupType_Desc = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    SystemId = table.Column<byte>(type: "tinyint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserGroupType", x => x.UserGroupType_Pkey);
                });

            migrationBuilder.CreateTable(
                name: "VentureAnalize_1",
                schema: "archive",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VentureAnalize_Pkey = table.Column<int>(type: "int", nullable: false),
                    Venture_Fkey = table.Column<int>(type: "int", nullable: true),
                    CreationDate = table.Column<string>(type: "char(10)", unicode: false, fixedLength: true, maxLength: 10, nullable: true),
                    TblProbability_Fkey = table.Column<int>(type: "int", nullable: true),
                    Intensity_Fkey = table.Column<int>(type: "int", nullable: true),
                    Compatibility_Fkey = table.Column<int>(type: "int", nullable: true),
                    Complexity_Fkey = table.Column<int>(type: "int", nullable: true),
                    Imediacy_Fkey = table.Column<int>(type: "int", nullable: true),
                    Durance_Fkey = table.Column<int>(type: "int", nullable: true),
                    Personeli_Fkey = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VentureAnalize_1", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "VentureControliState",
                columns: table => new
                {
                    VentureControliState_Pkey = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Description = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    PositionGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Revision = table.Column<long>(type: "bigint", nullable: false),
                    LegacyId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VentureControliState", x => x.VentureControliState_Pkey);
                    table.UniqueConstraint("AK_VentureControliState_PositionGuid_VentureControliState_Pkey", x => new { x.PositionGuid, x.VentureControliState_Pkey });
                });

            migrationBuilder.CreateTable(
                name: "VentureControliType",
                columns: table => new
                {
                    VentureControliType_Pkey = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VentureControli_Desc = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    PositionGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Revision = table.Column<long>(type: "bigint", nullable: false),
                    LegacyId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VentureControliType", x => x.VentureControliType_Pkey);
                    table.UniqueConstraint("AK_VentureControliType_PositionGuid_VentureControliType_Pkey", x => new { x.PositionGuid, x.VentureControliType_Pkey });
                });

            migrationBuilder.CreateTable(
                name: "VenturePeriod",
                columns: table => new
                {
                    VenturePeriod_Pkey = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StartDate = table.Column<string>(type: "char(10)", unicode: false, fixedLength: true, maxLength: 10, nullable: true),
                    EndDate = table.Column<string>(type: "char(10)", unicode: false, fixedLength: true, maxLength: 10, nullable: true),
                    ClosePeriod = table.Column<bool>(type: "bit", nullable: true),
                    PeriodDesc = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    IsDisplay = table.Column<bool>(type: "bit", nullable: true),
                    VenturePeriod_Fkey = table.Column<int>(type: "int", nullable: true),
                    PositionGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Revision = table.Column<long>(type: "bigint", nullable: false),
                    LegacyId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VenturePeriod", x => x.VenturePeriod_Pkey);
                    table.UniqueConstraint("AK_VenturePeriod_PositionGuid_VenturePeriod_Pkey", x => new { x.PositionGuid, x.VenturePeriod_Pkey });
                });

            migrationBuilder.CreateTable(
                name: "VentureRelation",
                columns: table => new
                {
                    VentureRelation_Pkey = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VRName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Office_Fkey = table.Column<int>(type: "int", nullable: true),
                    PositionGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Revision = table.Column<long>(type: "bigint", nullable: false),
                    LegacyId = table.Column<int>(type: "int", nullable: true),
                    UnitGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VentureRelation", x => x.VentureRelation_Pkey);
                });

            migrationBuilder.CreateTable(
                name: "VentureResponse",
                columns: table => new
                {
                    VentureResponse_Pkey = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ResponseDesc = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Response_Type = table.Column<short>(type: "smallint", nullable: true),
                    PositionGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Revision = table.Column<long>(type: "bigint", nullable: false),
                    LegacyId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VentureResponse", x => x.VentureResponse_Pkey);
                    table.UniqueConstraint("AK_VentureResponse_PositionGuid_VentureResponse_Pkey", x => new { x.PositionGuid, x.VentureResponse_Pkey });
                });

            migrationBuilder.CreateTable(
                name: "WorkFlow1",
                schema: "archive",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    WorkFlow_Pkey = table.Column<int>(type: "int", nullable: false),
                    TblForms_Fkey = table.Column<int>(type: "int", nullable: true),
                    TblMaster_Fkey = table.Column<int>(type: "int", nullable: true),
                    TblDetail_Fkey = table.Column<int>(type: "int", nullable: true),
                    FlwProcessBox_Fkey = table.Column<int>(type: "int", nullable: true),
                    Personeli_GetId = table.Column<int>(type: "int", nullable: true),
                    Personeli_GiveId = table.Column<int>(type: "int", nullable: true),
                    WorkFlow_Date = table.Column<string>(type: "char(10)", unicode: false, fixedLength: true, maxLength: 10, nullable: true),
                    WorkFlow_Time = table.Column<string>(type: "char(8)", unicode: false, fixedLength: true, maxLength: 8, nullable: true),
                    Comment = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    WorkFlow_IsRead = table.Column<bool>(type: "bit", nullable: true),
                    WorkFlow_TypeSend = table.Column<short>(type: "smallint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkFlow1", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "WorkFlowCopy",
                schema: "archive",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    WorkFlow_Pkey = table.Column<int>(type: "int", nullable: false),
                    TblForms_Fkey = table.Column<int>(type: "int", nullable: true),
                    TblMaster_Fkey = table.Column<int>(type: "int", nullable: true),
                    TblDetail_Fkey = table.Column<int>(type: "int", nullable: true),
                    FlwProcessBox_Fkey = table.Column<int>(type: "int", nullable: true),
                    Personeli_GetId = table.Column<int>(type: "int", nullable: true),
                    Personeli_GiveId = table.Column<int>(type: "int", nullable: true),
                    WorkFlow_Date = table.Column<string>(type: "char(10)", unicode: false, fixedLength: true, maxLength: 10, nullable: true),
                    WorkFlow_Time = table.Column<string>(type: "char(8)", unicode: false, fixedLength: true, maxLength: 8, nullable: true),
                    Comment = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    WorkFlow_IsRead = table.Column<bool>(type: "bit", nullable: true),
                    WorkFlow_TypeSend = table.Column<short>(type: "smallint", nullable: true),
                    WorkFlow_GetDate = table.Column<string>(type: "char(10)", unicode: false, fixedLength: true, maxLength: 10, nullable: true),
                    WorkFlow_GetTime = table.Column<string>(type: "varchar(8)", unicode: false, maxLength: 8, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkFlowCopy", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ForceRisk",
                columns: table => new
                {
                    ForceRisk_Pkey = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ForceRisk_Desc = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ForceRisk_Abbreviation = table.Column<string>(type: "varchar(2)", unicode: false, maxLength: 2, nullable: true),
                    Approach_Fkey = table.Column<int>(type: "int", nullable: true),
                    ForceRisk_IsFormIdentity = table.Column<bool>(type: "bit", nullable: true),
                    PositionGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Revision = table.Column<long>(type: "bigint", nullable: false),
                    LegacyId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ForceRisk", x => x.ForceRisk_Pkey);
                    table.UniqueConstraint("AK_ForceRisk_PositionGuid_ForceRisk_Pkey", x => new { x.PositionGuid, x.ForceRisk_Pkey });
                    table.ForeignKey(
                        name: "FK_ForceRisk_Approach_PositionGuid_Approach_Fkey",
                        columns: x => new { x.PositionGuid, x.Approach_Fkey },
                        principalTable: "Approach",
                        principalColumns: new[] { "PositionGuid", "Approach_Pkey" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "BookInfoDtl",
                columns: table => new
                {
                    BookInfoDtl_Pkey = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BookInfoHdr_Fkey = table.Column<int>(type: "int", nullable: true),
                    Chemical_Fkey = table.Column<int>(type: "int", nullable: true),
                    PositionGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Revision = table.Column<long>(type: "bigint", nullable: false),
                    LegacyId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BookInfoDtl", x => x.BookInfoDtl_Pkey);
                    table.UniqueConstraint("AK_BookInfoDtl_PositionGuid_BookInfoDtl_Pkey", x => new { x.PositionGuid, x.BookInfoDtl_Pkey });
                    table.ForeignKey(
                        name: "FK_BookInfoDtl_BookInfoHdr_PositionGuid_BookInfoHdr_Fkey",
                        columns: x => new { x.PositionGuid, x.BookInfoHdr_Fkey },
                        principalTable: "BookInfoHdr",
                        principalColumns: new[] { "PositionGuid", "BookInfoHdr_Pkey" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BookInfoDtl_Chemical_PositionGuid_Chemical_Fkey",
                        columns: x => new { x.PositionGuid, x.Chemical_Fkey },
                        principalTable: "Chemical",
                        principalColumns: new[] { "PositionGuid", "Chemical_Pkey" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "EnvFeatureAndEffectsDtl",
                columns: table => new
                {
                    EnvFeatureAndEffectsDtl_Pkey = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EnvFeatureAndEffectsHdr_Fkey = table.Column<int>(type: "int", nullable: true),
                    EnvActivity_Fkey = table.Column<int>(type: "int", nullable: true),
                    S_Fiziki = table.Column<double>(type: "float", nullable: true),
                    PhsicalId = table.Column<int>(type: "int", nullable: true),
                    S_Enteshar = table.Column<double>(type: "float", nullable: true),
                    DischargeId = table.Column<int>(type: "int", nullable: true),
                    S_Sami = table.Column<double>(type: "float", nullable: true),
                    TaxicId = table.Column<int>(type: "int", nullable: true),
                    S_Control = table.Column<double>(type: "float", nullable: true),
                    ControlId = table.Column<int>(type: "int", nullable: true),
                    S_Degree = table.Column<double>(type: "float", nullable: true),
                    DegreeId = table.Column<int>(type: "int", nullable: true),
                    S_Hasasiat = table.Column<double>(type: "float", nullable: true),
                    SensitivityId = table.Column<int>(type: "int", nullable: true),
                    S_Arzyabi = table.Column<double>(type: "float", nullable: true),
                    LifeCycleId = table.Column<int>(type: "int", nullable: true),
                    S_Elzamat = table.Column<double>(type: "float", nullable: true),
                    LegalreqId = table.Column<int>(type: "int", nullable: true),
                    S_Tahlil = table.Column<double>(type: "float", nullable: true),
                    WastOfReqId = table.Column<int>(type: "int", nullable: true),
                    Q_Qty = table.Column<int>(type: "int", nullable: true),
                    P_EhtemalVo = table.Column<int>(type: "int", nullable: true),
                    ProbabiliddadId = table.Column<int>(type: "int", nullable: true),
                    D_Ashkar = table.Column<double>(type: "float", nullable: true),
                    DetectabilityId = table.Column<int>(type: "int", nullable: true),
                    CF_ZaribControl = table.Column<double>(type: "float", nullable: true),
                    CoefficientId = table.Column<int>(type: "int", nullable: false),
                    Actions = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsNormal = table.Column<bool>(type: "bit", nullable: true),
                    IsnotNormal = table.Column<bool>(type: "bit", nullable: true),
                    IsEmergency = table.Column<bool>(type: "bit", nullable: true),
                    DangerType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    PositionGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Revision = table.Column<long>(type: "bigint", nullable: false),
                    LegacyId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EnvFeatureAndEffectsDtl", x => x.EnvFeatureAndEffectsDtl_Pkey);
                    table.UniqueConstraint("AK_EnvFeatureAndEffectsDtl_PositionGuid_EnvFeatureAndEffectsDtl_Pkey", x => new { x.PositionGuid, x.EnvFeatureAndEffectsDtl_Pkey });
                    table.ForeignKey(
                        name: "FK_EnvFeatureAndEffectsDtl_EnvActivity_PositionGuid_EnvActivity_Fkey",
                        columns: x => new { x.PositionGuid, x.EnvActivity_Fkey },
                        principalTable: "EnvActivity",
                        principalColumns: new[] { "PositionGuid", "EnvActivity_Pkey" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EnvFeatureAndEffectsDtl_EnvFeatureAndEffectsHdr_PositionGuid_EnvFeatureAndEffectsHdr_Fkey",
                        columns: x => new { x.PositionGuid, x.EnvFeatureAndEffectsHdr_Fkey },
                        principalTable: "EnvFeatureAndEffectsHdr",
                        principalColumns: new[] { "PositionGuid", "EnvFeatureAndEffectsHdr_Pkey" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "EnvTemplateActivity",
                columns: table => new
                {
                    EnvTemplateActivity_Pkey = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EnvActivity_Fkey = table.Column<int>(type: "int", nullable: true),
                    EnvTemplateOffice_Fkey = table.Column<int>(type: "int", nullable: true),
                    PositionGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Revision = table.Column<long>(type: "bigint", nullable: false),
                    LegacyId = table.Column<int>(type: "int", nullable: true),
                    UnitGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EnvTemplateActivity", x => x.EnvTemplateActivity_Pkey);
                    table.UniqueConstraint("AK_EnvTemplateActivity_PositionGuid_EnvTemplateActivity_Pkey", x => new { x.PositionGuid, x.EnvTemplateActivity_Pkey });
                    table.ForeignKey(
                        name: "FK_EnvTemplateActivity_EnvActivity_PositionGuid_EnvActivity_Fkey",
                        columns: x => new { x.PositionGuid, x.EnvActivity_Fkey },
                        principalTable: "EnvActivity",
                        principalColumns: new[] { "PositionGuid", "EnvActivity_Pkey" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EnvTemplateActivity_EnvTemplateOffice_PositionGuid_EnvTemplateOffice_Fkey",
                        columns: x => new { x.PositionGuid, x.EnvTemplateOffice_Fkey },
                        principalTable: "EnvTemplateOffice",
                        principalColumns: new[] { "PositionGuid", "EnvTemplateOffice_Pkey" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DtlStructure",
                columns: table => new
                {
                    DtlStructure_Pkey = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HdrStructure_Fkey = table.Column<int>(type: "int", nullable: true),
                    DtlStructure_Radif = table.Column<int>(type: "int", nullable: true),
                    DtlStructure_LName = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: true),
                    DtlStructure_FName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    DtlStructure_FldType = table.Column<short>(type: "smallint", nullable: true),
                    DtlStructure_ColNo = table.Column<int>(type: "int", nullable: true),
                    DtlStructure_CharCount = table.Column<int>(type: "int", nullable: true),
                    DtlStructure_StartIndex = table.Column<int>(type: "int", nullable: true),
                    PositionGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Revision = table.Column<long>(type: "bigint", nullable: false),
                    LegacyId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DtlStructure", x => x.DtlStructure_Pkey);
                    table.ForeignKey(
                        name: "FK_DtlStructure_HdrStructure_PositionGuid_HdrStructure_Fkey",
                        columns: x => new { x.PositionGuid, x.HdrStructure_Fkey },
                        principalTable: "HdrStructure",
                        principalColumns: new[] { "PositionGuid", "HdrStructure_Pkey" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RelationOfficeVenture",
                columns: table => new
                {
                    RelationOfficeVenture_Pkey = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Office_Fkey = table.Column<int>(type: "int", nullable: true),
                    RelationPersVenture_Fkey = table.Column<int>(type: "int", nullable: true),
                    PositionGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Revision = table.Column<long>(type: "bigint", nullable: false),
                    LegacyId = table.Column<int>(type: "int", nullable: true),
                    UnitGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RelationOfficeVenture", x => x.RelationOfficeVenture_Pkey);
                    table.ForeignKey(
                        name: "FK_RelationOfficeVenture_RelationPersVenture_PositionGuid_RelationPersVenture_Fkey",
                        columns: x => new { x.PositionGuid, x.RelationPersVenture_Fkey },
                        principalTable: "RelationPersVenture",
                        principalColumns: new[] { "PositionGuid", "RelationPersVenture_Pkey" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AccessRiskForms",
                columns: table => new
                {
                    AccessRiskForms_Pkey = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RiskForms_Fkey = table.Column<int>(type: "int", nullable: true),
                    Personeli_Fkey = table.Column<int>(type: "int", nullable: true),
                    PositionGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Revision = table.Column<long>(type: "bigint", nullable: false),
                    LegacyId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AccessRiskForms", x => x.AccessRiskForms_Pkey);
                    table.ForeignKey(
                        name: "FK_AccessRiskForms_RiskForms_PositionGuid_RiskForms_Fkey",
                        columns: x => new { x.PositionGuid, x.RiskForms_Fkey },
                        principalTable: "RiskForms",
                        principalColumns: new[] { "PositionGuid", "RiskForms_Pkey" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RiskMain",
                columns: table => new
                {
                    RiskMain_Pkey = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RiskForms_Fkey = table.Column<int>(type: "int", nullable: true),
                    RiskMain_Date = table.Column<string>(type: "char(10)", unicode: false, fixedLength: true, maxLength: 10, nullable: true),
                    Personeli_Fkey = table.Column<int>(type: "int", nullable: true),
                    RiskMain_pType = table.Column<short>(type: "smallint", nullable: true),
                    RiskMain_GroupDesc = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    RiskMain_Desc = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    RiskMain_Payamad1 = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    RiskMain_Payamad2 = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    RiskMain_Payamad3 = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    RiskMain_Comment = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RiskMain_TimeRisk = table.Column<short>(type: "smallint", nullable: true),
                    RiskMain_LocationType = table.Column<short>(type: "smallint", nullable: true),
                    RiskMain_Identity = table.Column<short>(type: "smallint", nullable: true),
                    RiskTypeInside_Fkey = table.Column<int>(type: "int", nullable: true),
                    Office_Fkey = table.Column<int>(type: "int", nullable: true),
                    RiskType_Fkey = table.Column<int>(type: "int", nullable: true),
                    PositionGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Revision = table.Column<long>(type: "bigint", nullable: false),
                    LegacyId = table.Column<int>(type: "int", nullable: true),
                    UnitGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RiskMain", x => x.RiskMain_Pkey);
                    table.UniqueConstraint("AK_RiskMain_PositionGuid_RiskMain_Pkey", x => new { x.PositionGuid, x.RiskMain_Pkey });
                    table.ForeignKey(
                        name: "FK_RiskMain_RiskForms_PositionGuid_RiskForms_Fkey",
                        columns: x => new { x.PositionGuid, x.RiskForms_Fkey },
                        principalTable: "RiskForms",
                        principalColumns: new[] { "PositionGuid", "RiskForms_Pkey" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RiskMain_RiskTypeInside_PositionGuid_RiskTypeInside_Fkey",
                        columns: x => new { x.PositionGuid, x.RiskTypeInside_Fkey },
                        principalTable: "RiskTypeInside",
                        principalColumns: new[] { "PositionGuid", "RiskTypeInside_Pkey" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RiskMain_RiskType_PositionGuid_RiskType_Fkey",
                        columns: x => new { x.PositionGuid, x.RiskType_Fkey },
                        principalTable: "RiskType",
                        principalColumns: new[] { "PositionGuid", "Id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ProcessDorehHdr",
                columns: table => new
                {
                    ProcessDorehHdr_Pkey = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProcessDorehHdr_Desc = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    TblForms_Fkey = table.Column<int>(type: "int", nullable: true),
                    PositionGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Revision = table.Column<long>(type: "bigint", nullable: false),
                    LegacyId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProcessDorehHdr", x => x.ProcessDorehHdr_Pkey);
                    table.UniqueConstraint("AK_ProcessDorehHdr_PositionGuid_ProcessDorehHdr_Pkey", x => new { x.PositionGuid, x.ProcessDorehHdr_Pkey });
                    table.ForeignKey(
                        name: "FK_ProcessDorehHdr_TblForms_PositionGuid_TblForms_Fkey",
                        columns: x => new { x.PositionGuid, x.TblForms_Fkey },
                        principalTable: "TblForms",
                        principalColumns: new[] { "PositionGuid", "TblForms_Pkey" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "VentureColumnName",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    TblFormsId = table.Column<int>(type: "int", nullable: true),
                    PositionGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Revision = table.Column<long>(type: "bigint", nullable: false),
                    LegacyId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VentureColumnName", x => x.Id);
                    table.UniqueConstraint("AK_VentureColumnName_PositionGuid_Id", x => new { x.PositionGuid, x.Id });
                    table.ForeignKey(
                        name: "FK_VentureColumnName_TblForms_PositionGuid_TblFormsId",
                        columns: x => new { x.PositionGuid, x.TblFormsId },
                        principalTable: "TblForms",
                        principalColumns: new[] { "PositionGuid", "TblForms_Pkey" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "WorkFlow",
                columns: table => new
                {
                    WorkFlow_Pkey = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TblForms_Fkey = table.Column<int>(type: "int", nullable: true),
                    TblMaster_Fkey = table.Column<int>(type: "int", nullable: true),
                    TblDetail_Fkey = table.Column<int>(type: "int", nullable: true),
                    FlwProcessBox_Fkey = table.Column<int>(type: "int", nullable: true),
                    Personeli_GetId = table.Column<int>(type: "int", nullable: true),
                    Personeli_GiveId = table.Column<int>(type: "int", nullable: true),
                    WorkFlow_Date = table.Column<string>(type: "char(10)", unicode: false, fixedLength: true, maxLength: 10, nullable: true),
                    WorkFlow_Time = table.Column<string>(type: "char(8)", unicode: false, fixedLength: true, maxLength: 8, nullable: true),
                    Comment = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    WorkFlow_IsRead = table.Column<bool>(type: "bit", nullable: true),
                    WorkFlow_TypeSend = table.Column<short>(type: "smallint", nullable: true),
                    WorkFlow_GetDate = table.Column<string>(type: "char(10)", unicode: false, fixedLength: true, maxLength: 10, nullable: true),
                    WorkFlow_GetTime = table.Column<string>(type: "varchar(8)", unicode: false, maxLength: 8, nullable: true),
                    PositionGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Revision = table.Column<long>(type: "bigint", nullable: false),
                    LegacyId = table.Column<int>(type: "int", nullable: true),
                    SenderPositionGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ReceiverPositionGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkFlow", x => x.WorkFlow_Pkey);
                    table.ForeignKey(
                        name: "FK_WorkFlow_FlwProcessBox_PositionGuid_FlwProcessBox_Fkey",
                        columns: x => new { x.PositionGuid, x.FlwProcessBox_Fkey },
                        principalTable: "FlwProcessBox",
                        principalColumns: new[] { "PositionGuid", "FlwProcessBox_Pkey" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WorkFlow_TblForms_PositionGuid_TblForms_Fkey",
                        columns: x => new { x.PositionGuid, x.TblForms_Fkey },
                        principalTable: "TblForms",
                        principalColumns: new[] { "PositionGuid", "TblForms_Pkey" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "GradeRisk",
                columns: table => new
                {
                    GradeRisk_Pkey = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Probability_Fkey = table.Column<int>(type: "int", nullable: true),
                    ForceRisk_Fkey = table.Column<int>(type: "int", nullable: true),
                    Consequence_Fkey = table.Column<int>(type: "int", nullable: true),
                    PositionGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Revision = table.Column<long>(type: "bigint", nullable: false),
                    LegacyId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GradeRisk", x => x.GradeRisk_Pkey);
                    table.ForeignKey(
                        name: "FK_GradeRisk_Consequence_PositionGuid_Consequence_Fkey",
                        columns: x => new { x.PositionGuid, x.Consequence_Fkey },
                        principalTable: "Consequence",
                        principalColumns: new[] { "PositionGuid", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GradeRisk_ForceRisk_PositionGuid_ForceRisk_Fkey",
                        columns: x => new { x.PositionGuid, x.ForceRisk_Fkey },
                        principalTable: "ForceRisk",
                        principalColumns: new[] { "PositionGuid", "ForceRisk_Pkey" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GradeRisk_Probability_PositionGuid_Probability_Fkey",
                        columns: x => new { x.PositionGuid, x.Probability_Fkey },
                        principalTable: "Probability",
                        principalColumns: new[] { "PositionGuid", "Id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "BookInfoText",
                columns: table => new
                {
                    BookInfoText_Pkey = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BookInfoDtl_Fkey = table.Column<int>(type: "int", nullable: true),
                    BookInfoText_Desc = table.Column<byte[]>(type: "varbinary(max)", nullable: true),
                    PositionGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Revision = table.Column<long>(type: "bigint", nullable: false),
                    LegacyId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BookInfoText", x => x.BookInfoText_Pkey);
                    table.ForeignKey(
                        name: "FK_BookInfoText_BookInfoDtl_PositionGuid_BookInfoDtl_Fkey",
                        columns: x => new { x.PositionGuid, x.BookInfoDtl_Fkey },
                        principalTable: "BookInfoDtl",
                        principalColumns: new[] { "PositionGuid", "BookInfoDtl_Pkey" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "EnvEffectsList",
                columns: table => new
                {
                    EnvEffectsList_Pkey = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TableValue_Fkey = table.Column<int>(type: "int", nullable: true),
                    EnvFeatureAndEffectsDtl_Fkey = table.Column<int>(type: "int", nullable: true),
                    EnvEffectsList_Type = table.Column<short>(type: "smallint", nullable: true),
                    PositionGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Revision = table.Column<long>(type: "bigint", nullable: false),
                    LegacyId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EnvEffectsList", x => x.EnvEffectsList_Pkey);
                    table.ForeignKey(
                        name: "FK_EnvEffectsList_EnvFeatureAndEffectsDtl_PositionGuid_EnvFeatureAndEffectsDtl_Fkey",
                        columns: x => new { x.PositionGuid, x.EnvFeatureAndEffectsDtl_Fkey },
                        principalTable: "EnvFeatureAndEffectsDtl",
                        principalColumns: new[] { "PositionGuid", "EnvFeatureAndEffectsDtl_Pkey" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "QFeatureEffects",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ParameterFeatureEffectsId = table.Column<int>(type: "int", nullable: true),
                    ParameterQtyFeatureEffectsId = table.Column<int>(type: "int", nullable: true),
                    EnvFeatureAndEffectsDtlId = table.Column<int>(type: "int", nullable: true),
                    Amount = table.Column<double>(type: "float", nullable: true),
                    ParameterFeatureEffectsGuid = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    PositionGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Revision = table.Column<long>(type: "bigint", nullable: false),
                    LegacyId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QFeatureEffects", x => x.Id);
                    table.ForeignKey(
                        name: "FK_QFeatureEffects_EnvFeatureAndEffectsDtl_PositionGuid_EnvFeatureAndEffectsDtlId",
                        columns: x => new { x.PositionGuid, x.EnvFeatureAndEffectsDtlId },
                        principalTable: "EnvFeatureAndEffectsDtl",
                        principalColumns: new[] { "PositionGuid", "EnvFeatureAndEffectsDtl_Pkey" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_QFeatureEffects_ParameterFeatureEffects_PositionGuid_ParameterFeatureEffectsId",
                        columns: x => new { x.PositionGuid, x.ParameterFeatureEffectsId },
                        principalTable: "ParameterFeatureEffects",
                        principalColumns: new[] { "PositionGuid", "Id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "EnvTemplateFeature",
                columns: table => new
                {
                    EnvTemplateFeature_Pkey = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Table_Fkey = table.Column<int>(type: "int", nullable: true),
                    EnvTemplateActivity_Fkey = table.Column<int>(type: "int", nullable: true),
                    EnvTemplateFeature_pType = table.Column<byte>(type: "tinyint", nullable: true),
                    PositionGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Revision = table.Column<long>(type: "bigint", nullable: false),
                    LegacyId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EnvTemplateFeature", x => x.EnvTemplateFeature_Pkey);
                    table.ForeignKey(
                        name: "FK_EnvTemplateFeature_EnvTemplateActivity_PositionGuid_EnvTemplateActivity_Fkey",
                        columns: x => new { x.PositionGuid, x.EnvTemplateActivity_Fkey },
                        principalTable: "EnvTemplateActivity",
                        principalColumns: new[] { "PositionGuid", "EnvTemplateActivity_Pkey" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "JobHazardsHdr",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Creator = table.Column<int>(type: "int", nullable: true),
                    CreationDate = table.Column<string>(type: "char(10)", unicode: false, fixedLength: true, maxLength: 10, nullable: true),
                    Title = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    HazarsTypeId = table.Column<int>(type: "int", nullable: true),
                    OfficeId = table.Column<int>(type: "int", nullable: true),
                    FormNumber = table.Column<int>(type: "int", nullable: true),
                    FormDate = table.Column<string>(type: "char(10)", unicode: false, fixedLength: true, maxLength: 10, nullable: true),
                    ProcessDorehHdrId = table.Column<int>(type: "int", nullable: true),
                    FlwProcBoxId = table.Column<int>(type: "int", nullable: true),
                    NormalType = table.Column<short>(type: "smallint", nullable: true),
                    TypeSend = table.Column<short>(type: "smallint", nullable: true),
                    JobHazardsPeriodId = table.Column<int>(type: "int", nullable: true),
                    PositionGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Revision = table.Column<long>(type: "bigint", nullable: false),
                    LegacyId = table.Column<int>(type: "int", nullable: true),
                    UnitGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JobHazardsHdr", x => x.Id);
                    table.UniqueConstraint("AK_JobHazardsHdr_PositionGuid_Id", x => new { x.PositionGuid, x.Id });
                    table.ForeignKey(
                        name: "FK_JobHazardsHdr_FlwProcessBox_PositionGuid_FlwProcBoxId",
                        columns: x => new { x.PositionGuid, x.FlwProcBoxId },
                        principalTable: "FlwProcessBox",
                        principalColumns: new[] { "PositionGuid", "FlwProcessBox_Pkey" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_JobHazardsHdr_HazarsType_PositionGuid_HazarsTypeId",
                        columns: x => new { x.PositionGuid, x.HazarsTypeId },
                        principalTable: "HazarsType",
                        principalColumns: new[] { "PositionGuid", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_JobHazardsHdr_JobHazardsPeriod_PositionGuid_JobHazardsPeriodId",
                        columns: x => new { x.PositionGuid, x.JobHazardsPeriodId },
                        principalTable: "JobHazardsPeriod",
                        principalColumns: new[] { "PositionGuid", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_JobHazardsHdr_ProcessDorehHdr_PositionGuid_ProcessDorehHdrId",
                        columns: x => new { x.PositionGuid, x.ProcessDorehHdrId },
                        principalTable: "ProcessDorehHdr",
                        principalColumns: new[] { "PositionGuid", "ProcessDorehHdr_Pkey" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ProcessDorehDtl",
                columns: table => new
                {
                    ProcessDorehDtl_Pkey = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProcessDorehHdr_Fkey = table.Column<int>(type: "int", nullable: true),
                    FlwProcessBox_Fkey = table.Column<int>(type: "int", nullable: true),
                    ProcessDorehDtl_Step = table.Column<int>(type: "int", nullable: true),
                    PositionGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Revision = table.Column<long>(type: "bigint", nullable: false),
                    LegacyId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProcessDorehDtl", x => x.ProcessDorehDtl_Pkey);
                    table.ForeignKey(
                        name: "FK_ProcessDorehDtl_FlwProcessBox_PositionGuid_FlwProcessBox_Fkey",
                        columns: x => new { x.PositionGuid, x.FlwProcessBox_Fkey },
                        principalTable: "FlwProcessBox",
                        principalColumns: new[] { "PositionGuid", "FlwProcessBox_Pkey" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProcessDorehDtl_ProcessDorehHdr_PositionGuid_ProcessDorehHdr_Fkey",
                        columns: x => new { x.PositionGuid, x.ProcessDorehHdr_Fkey },
                        principalTable: "ProcessDorehHdr",
                        principalColumns: new[] { "PositionGuid", "ProcessDorehHdr_Pkey" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RiskAnalize",
                columns: table => new
                {
                    RiskAnalize_Pkey = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RiskAnalize_Date = table.Column<string>(type: "char(10)", unicode: false, fixedLength: true, maxLength: 10, nullable: true),
                    RiskAnalize_No = table.Column<string>(type: "varchar(10)", unicode: false, maxLength: 10, nullable: true),
                    RiskMain_Fkey = table.Column<int>(type: "int", nullable: true),
                    Consequence_Fkey = table.Column<int>(type: "int", nullable: true),
                    Probability_Fkey = table.Column<int>(type: "int", nullable: true),
                    Approach_ListFkey = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: true),
                    Personeli_Fkey = table.Column<int>(type: "int", nullable: true),
                    FlwProcessBox_Fkey = table.Column<int>(type: "int", nullable: true),
                    ProcessDorehHdr_Fkey = table.Column<int>(type: "int", nullable: true),
                    PositionGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Revision = table.Column<long>(type: "bigint", nullable: false),
                    LegacyId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RiskAnalize", x => x.RiskAnalize_Pkey);
                    table.UniqueConstraint("AK_RiskAnalize_PositionGuid_RiskAnalize_Pkey", x => new { x.PositionGuid, x.RiskAnalize_Pkey });
                    table.ForeignKey(
                        name: "FK_RiskAnalize_Consequence_PositionGuid_Consequence_Fkey",
                        columns: x => new { x.PositionGuid, x.Consequence_Fkey },
                        principalTable: "Consequence",
                        principalColumns: new[] { "PositionGuid", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RiskAnalize_FlwProcessBox_PositionGuid_FlwProcessBox_Fkey",
                        columns: x => new { x.PositionGuid, x.FlwProcessBox_Fkey },
                        principalTable: "FlwProcessBox",
                        principalColumns: new[] { "PositionGuid", "FlwProcessBox_Pkey" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RiskAnalize_Probability_PositionGuid_Probability_Fkey",
                        columns: x => new { x.PositionGuid, x.Probability_Fkey },
                        principalTable: "Probability",
                        principalColumns: new[] { "PositionGuid", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RiskAnalize_ProcessDorehHdr_PositionGuid_ProcessDorehHdr_Fkey",
                        columns: x => new { x.PositionGuid, x.ProcessDorehHdr_Fkey },
                        principalTable: "ProcessDorehHdr",
                        principalColumns: new[] { "PositionGuid", "ProcessDorehHdr_Pkey" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RiskAnalize_RiskMain_PositionGuid_RiskMain_Fkey",
                        columns: x => new { x.PositionGuid, x.RiskMain_Fkey },
                        principalTable: "RiskMain",
                        principalColumns: new[] { "PositionGuid", "RiskMain_Pkey" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RiskHdr",
                columns: table => new
                {
                    RiskHdr_Pkey = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Personeli_Fkey = table.Column<int>(type: "int", nullable: true),
                    RiskHdr_Date = table.Column<string>(type: "char(10)", unicode: false, fixedLength: true, maxLength: 10, nullable: true),
                    RiskHdr_No = table.Column<int>(type: "int", nullable: true),
                    TblOffice_Fkey = table.Column<int>(type: "int", nullable: true),
                    FlwProcessBox_Fkey = table.Column<int>(type: "int", nullable: true),
                    ProcessDorehHdr_Fkey = table.Column<int>(type: "int", nullable: true),
                    RiskForms_Fkey = table.Column<int>(type: "int", nullable: true),
                    FormHdrOuter_Fkey = table.Column<int>(type: "int", nullable: true),
                    PositionGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Revision = table.Column<long>(type: "bigint", nullable: false),
                    LegacyId = table.Column<int>(type: "int", nullable: true),
                    UnitGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RiskHdr", x => x.RiskHdr_Pkey);
                    table.UniqueConstraint("AK_RiskHdr_PositionGuid_RiskHdr_Pkey", x => new { x.PositionGuid, x.RiskHdr_Pkey });
                    table.ForeignKey(
                        name: "FK_RiskHdr_FlwProcessBox_PositionGuid_FlwProcessBox_Fkey",
                        columns: x => new { x.PositionGuid, x.FlwProcessBox_Fkey },
                        principalTable: "FlwProcessBox",
                        principalColumns: new[] { "PositionGuid", "FlwProcessBox_Pkey" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RiskHdr_ProcessDorehHdr_PositionGuid_ProcessDorehHdr_Fkey",
                        columns: x => new { x.PositionGuid, x.ProcessDorehHdr_Fkey },
                        principalTable: "ProcessDorehHdr",
                        principalColumns: new[] { "PositionGuid", "ProcessDorehHdr_Pkey" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RiskHdr_RiskForms_PositionGuid_RiskForms_Fkey",
                        columns: x => new { x.PositionGuid, x.RiskForms_Fkey },
                        principalTable: "RiskForms",
                        principalColumns: new[] { "PositionGuid", "RiskForms_Pkey" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Venture",
                columns: table => new
                {
                    Venture_Pkey = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Personeli_Fkey = table.Column<int>(type: "int", nullable: true),
                    UserGroup_Fkey = table.Column<int>(type: "int", nullable: true),
                    RiskTypeInside_Fkey = table.Column<int>(type: "int", nullable: true),
                    Office_Fkey = table.Column<int>(type: "int", nullable: true),
                    FormNumber = table.Column<string>(type: "varchar(10)", unicode: false, maxLength: 10, nullable: true),
                    Vtype = table.Column<short>(type: "smallint", nullable: true),
                    Descript = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    VentureIdentity = table.Column<int>(type: "int", nullable: true),
                    CreationDate = table.Column<string>(type: "char(10)", unicode: false, fixedLength: true, maxLength: 10, nullable: true),
                    DateWrite = table.Column<string>(type: "char(10)", unicode: false, fixedLength: true, maxLength: 10, nullable: true),
                    FlwProcessBox_Fkey = table.Column<int>(type: "int", nullable: true),
                    ProcessDorehHdr_Fkey = table.Column<int>(type: "int", nullable: true),
                    Impact_Fkey = table.Column<int>(type: "int", nullable: true),
                    TypeSend = table.Column<short>(type: "smallint", nullable: true),
                    Period_Fkey = table.Column<int>(type: "int", nullable: true),
                    VentureResponse_Fkey = table.Column<int>(type: "int", nullable: true),
                    TopReport = table.Column<int>(type: "int", nullable: true),
                    ManageChangeNo = table.Column<string>(type: "nvarchar(11)", maxLength: 11, nullable: true),
                    PositionGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Revision = table.Column<long>(type: "bigint", nullable: false),
                    LegacyId = table.Column<int>(type: "int", nullable: true),
                    UnitGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Venture", x => x.Venture_Pkey);
                    table.UniqueConstraint("AK_Venture_PositionGuid_Venture_Pkey", x => new { x.PositionGuid, x.Venture_Pkey });
                    table.ForeignKey(
                        name: "FK_Venture_FlwProcessBox_PositionGuid_FlwProcessBox_Fkey",
                        columns: x => new { x.PositionGuid, x.FlwProcessBox_Fkey },
                        principalTable: "FlwProcessBox",
                        principalColumns: new[] { "PositionGuid", "FlwProcessBox_Pkey" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Venture_Impact_PositionGuid_Impact_Fkey",
                        columns: x => new { x.PositionGuid, x.Impact_Fkey },
                        principalTable: "Impact",
                        principalColumns: new[] { "PositionGuid", "Impact_Pkey" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Venture_ProcessDorehHdr_PositionGuid_ProcessDorehHdr_Fkey",
                        columns: x => new { x.PositionGuid, x.ProcessDorehHdr_Fkey },
                        principalTable: "ProcessDorehHdr",
                        principalColumns: new[] { "PositionGuid", "ProcessDorehHdr_Pkey" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Venture_RiskTypeInside_PositionGuid_RiskTypeInside_Fkey",
                        columns: x => new { x.PositionGuid, x.RiskTypeInside_Fkey },
                        principalTable: "RiskTypeInside",
                        principalColumns: new[] { "PositionGuid", "RiskTypeInside_Pkey" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Venture_VenturePeriod_PositionGuid_Period_Fkey",
                        columns: x => new { x.PositionGuid, x.Period_Fkey },
                        principalTable: "VenturePeriod",
                        principalColumns: new[] { "PositionGuid", "VenturePeriod_Pkey" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Venture_VentureResponse_PositionGuid_VentureResponse_Fkey",
                        columns: x => new { x.PositionGuid, x.VentureResponse_Fkey },
                        principalTable: "VentureResponse",
                        principalColumns: new[] { "PositionGuid", "VentureResponse_Pkey" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Compatibility",
                columns: table => new
                {
                    Compatibility_Pkey = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CompatibilityDesc = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    CompatibilityNo = table.Column<int>(type: "int", nullable: true),
                    VentureColumnNameId = table.Column<int>(type: "int", nullable: true),
                    VentureType = table.Column<short>(type: "smallint", nullable: true),
                    PositionGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Revision = table.Column<long>(type: "bigint", nullable: false),
                    LegacyId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Compatibility", x => x.Compatibility_Pkey);
                    table.UniqueConstraint("AK_Compatibility_PositionGuid_Compatibility_Pkey", x => new { x.PositionGuid, x.Compatibility_Pkey });
                    table.ForeignKey(
                        name: "FK_Compatibility_VentureColumnName_PositionGuid_VentureColumnNameId",
                        columns: x => new { x.PositionGuid, x.VentureColumnNameId },
                        principalTable: "VentureColumnName",
                        principalColumns: new[] { "PositionGuid", "Id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Intensity",
                columns: table => new
                {
                    Intensity_Pkey = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IntensityFactor = table.Column<int>(type: "int", nullable: true),
                    IntensityTitle = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    IntensityRange = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    VentureColumnNameId = table.Column<int>(type: "int", nullable: true),
                    VentureType = table.Column<short>(type: "smallint", nullable: true),
                    PositionGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Revision = table.Column<long>(type: "bigint", nullable: false),
                    LegacyId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Intensity", x => x.Intensity_Pkey);
                    table.UniqueConstraint("AK_Intensity_PositionGuid_Intensity_Pkey", x => new { x.PositionGuid, x.Intensity_Pkey });
                    table.ForeignKey(
                        name: "FK_Intensity_VentureColumnName_PositionGuid_VentureColumnNameId",
                        columns: x => new { x.PositionGuid, x.VentureColumnNameId },
                        principalTable: "VentureColumnName",
                        principalColumns: new[] { "PositionGuid", "Id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Tbl_Probability",
                columns: table => new
                {
                    Probability_Pkey = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProbabilityDesc = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ProbabilityNo = table.Column<int>(type: "int", nullable: true),
                    VentureColumnNameId = table.Column<int>(type: "int", nullable: true),
                    VentureType = table.Column<short>(type: "smallint", nullable: true),
                    PositionGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Revision = table.Column<long>(type: "bigint", nullable: false),
                    LegacyId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tbl_Probability", x => x.Probability_Pkey);
                    table.UniqueConstraint("AK_Tbl_Probability_PositionGuid_Probability_Pkey", x => new { x.PositionGuid, x.Probability_Pkey });
                    table.ForeignKey(
                        name: "FK_Tbl_Probability_VentureColumnName_PositionGuid_VentureColumnNameId",
                        columns: x => new { x.PositionGuid, x.VentureColumnNameId },
                        principalTable: "VentureColumnName",
                        principalColumns: new[] { "PositionGuid", "Id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "JobHazardsAgent",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    JobHazardsHdrId = table.Column<int>(type: "int", nullable: true),
                    Model = table.Column<short>(type: "smallint", nullable: true),
                    Creator = table.Column<int>(type: "int", nullable: true),
                    CreationDate = table.Column<string>(type: "char(10)", unicode: false, fixedLength: true, maxLength: 10, nullable: true),
                    PositionGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Revision = table.Column<long>(type: "bigint", nullable: false),
                    LegacyId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JobHazardsAgent", x => x.Id);
                    table.ForeignKey(
                        name: "FK_JobHazardsAgent_JobHazardsHdr_PositionGuid_JobHazardsHdrId",
                        columns: x => new { x.PositionGuid, x.JobHazardsHdrId },
                        principalTable: "JobHazardsHdr",
                        principalColumns: new[] { "PositionGuid", "Id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RiskAnalizeLog",
                columns: table => new
                {
                    RiskAnalizeLog_Pkey = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RiskAnalizeLog_Date = table.Column<string>(type: "char(10)", unicode: false, fixedLength: true, maxLength: 10, nullable: true),
                    Personeli_Fkey = table.Column<int>(type: "int", nullable: true),
                    RiskAnalize_Fkey = table.Column<int>(type: "int", nullable: true),
                    RiskMain_Fkey = table.Column<int>(type: "int", nullable: true),
                    RiskAnalize_BeforeDate = table.Column<string>(type: "char(10)", unicode: false, fixedLength: true, maxLength: 10, nullable: true),
                    Consequence_BeforeFkey = table.Column<int>(type: "int", nullable: true),
                    Probability_BeforeFkey = table.Column<int>(type: "int", nullable: true),
                    Approach_BeforeListFkey = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: true),
                    FlwProcessBox_Fkey = table.Column<int>(type: "int", nullable: true),
                    ProcessDorehHdr_Fkey = table.Column<int>(type: "int", nullable: true),
                    RiskAnalize_AfterDate = table.Column<string>(type: "char(10)", unicode: false, fixedLength: true, maxLength: 10, nullable: true),
                    Consequence_AfterFkey = table.Column<int>(type: "int", nullable: true),
                    Approach_AfterListFkey = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: true),
                    PositionGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Revision = table.Column<long>(type: "bigint", nullable: false),
                    LegacyId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RiskAnalizeLog", x => x.RiskAnalizeLog_Pkey);
                    table.ForeignKey(
                        name: "FK_RiskAnalizeLog_Consequence_PositionGuid_Consequence_AfterFkey",
                        columns: x => new { x.PositionGuid, x.Consequence_AfterFkey },
                        principalTable: "Consequence",
                        principalColumns: new[] { "PositionGuid", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RiskAnalizeLog_Consequence_PositionGuid_Consequence_BeforeFkey",
                        columns: x => new { x.PositionGuid, x.Consequence_BeforeFkey },
                        principalTable: "Consequence",
                        principalColumns: new[] { "PositionGuid", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RiskAnalizeLog_FlwProcessBox_PositionGuid_FlwProcessBox_Fkey",
                        columns: x => new { x.PositionGuid, x.FlwProcessBox_Fkey },
                        principalTable: "FlwProcessBox",
                        principalColumns: new[] { "PositionGuid", "FlwProcessBox_Pkey" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RiskAnalizeLog_Probability_PositionGuid_Probability_BeforeFkey",
                        columns: x => new { x.PositionGuid, x.Probability_BeforeFkey },
                        principalTable: "Probability",
                        principalColumns: new[] { "PositionGuid", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RiskAnalizeLog_ProcessDorehHdr_PositionGuid_ProcessDorehHdr_Fkey",
                        columns: x => new { x.PositionGuid, x.ProcessDorehHdr_Fkey },
                        principalTable: "ProcessDorehHdr",
                        principalColumns: new[] { "PositionGuid", "ProcessDorehHdr_Pkey" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RiskAnalizeLog_RiskAnalize_PositionGuid_RiskAnalize_Fkey",
                        columns: x => new { x.PositionGuid, x.RiskAnalize_Fkey },
                        principalTable: "RiskAnalize",
                        principalColumns: new[] { "PositionGuid", "RiskAnalize_Pkey" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RiskAnalizeLog_RiskMain_PositionGuid_RiskMain_Fkey",
                        columns: x => new { x.PositionGuid, x.RiskMain_Fkey },
                        principalTable: "RiskMain",
                        principalColumns: new[] { "PositionGuid", "RiskMain_Pkey" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RiskControl",
                columns: table => new
                {
                    RiskControl_Pkey = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RiskControl_pType = table.Column<short>(type: "smallint", nullable: true),
                    RiskControl_Comment = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TblMaster_Fkey = table.Column<int>(type: "int", nullable: true),
                    RiskAnalize_Fkey = table.Column<int>(type: "int", nullable: true),
                    RiskMain_Fkey = table.Column<int>(type: "int", nullable: true),
                    PositionGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Revision = table.Column<long>(type: "bigint", nullable: false),
                    LegacyId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RiskControl", x => x.RiskControl_Pkey);
                    table.ForeignKey(
                        name: "FK_RiskControl_RiskAnalize_PositionGuid_RiskAnalize_Fkey",
                        columns: x => new { x.PositionGuid, x.RiskAnalize_Fkey },
                        principalTable: "RiskAnalize",
                        principalColumns: new[] { "PositionGuid", "RiskAnalize_Pkey" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RiskControl_RiskMain_PositionGuid_RiskMain_Fkey",
                        columns: x => new { x.PositionGuid, x.RiskMain_Fkey },
                        principalTable: "RiskMain",
                        principalColumns: new[] { "PositionGuid", "RiskMain_Pkey" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RiskDtl",
                columns: table => new
                {
                    RiskDtl_Pkey = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RiskHdr_Fkey = table.Column<int>(type: "int", nullable: true),
                    RiskDtl_Desc = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    RiskType_Fkey = table.Column<int>(type: "int", nullable: true),
                    Consequence_Fkey = table.Column<int>(type: "int", nullable: true),
                    Probability_Fkey = table.Column<int>(type: "int", nullable: true),
                    FormOuter_Fkey = table.Column<int>(type: "int", nullable: true),
                    RiskDtl_AmelType = table.Column<short>(type: "smallint", nullable: true),
                    Approach_ListFkey = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: true),
                    PositionGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Revision = table.Column<long>(type: "bigint", nullable: false),
                    LegacyId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RiskDtl", x => x.RiskDtl_Pkey);
                    table.UniqueConstraint("AK_RiskDtl_PositionGuid_RiskDtl_Pkey", x => new { x.PositionGuid, x.RiskDtl_Pkey });
                    table.ForeignKey(
                        name: "FK_RiskDtl_Consequence_PositionGuid_Consequence_Fkey",
                        columns: x => new { x.PositionGuid, x.Consequence_Fkey },
                        principalTable: "Consequence",
                        principalColumns: new[] { "PositionGuid", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RiskDtl_Probability_PositionGuid_Probability_Fkey",
                        columns: x => new { x.PositionGuid, x.Probability_Fkey },
                        principalTable: "Probability",
                        principalColumns: new[] { "PositionGuid", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RiskDtl_RiskHdr_PositionGuid_RiskHdr_Fkey",
                        columns: x => new { x.PositionGuid, x.RiskHdr_Fkey },
                        principalTable: "RiskHdr",
                        principalColumns: new[] { "PositionGuid", "RiskHdr_Pkey" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RiskDtl_RiskType_PositionGuid_RiskType_Fkey",
                        columns: x => new { x.PositionGuid, x.RiskType_Fkey },
                        principalTable: "RiskType",
                        principalColumns: new[] { "PositionGuid", "Id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TblConvertRisk",
                columns: table => new
                {
                    TblConvertRisk_Pkey = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Type = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Probability = table.Column<string>(type: "varchar(2)", unicode: false, maxLength: 2, nullable: true),
                    Consequence = table.Column<string>(type: "varchar(10)", unicode: false, maxLength: 10, nullable: true),
                    RiskActions = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    RiskHdr_Fkey = table.Column<int>(type: "int", nullable: true),
                    Personeli_Fkey = table.Column<int>(type: "int", nullable: true),
                    Comment = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RiskActionsPerior = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PositionGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Revision = table.Column<long>(type: "bigint", nullable: false),
                    LegacyId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TblConvertRisk", x => x.TblConvertRisk_Pkey);
                    table.ForeignKey(
                        name: "FK_TblConvertRisk_RiskHdr_PositionGuid_RiskHdr_Fkey",
                        columns: x => new { x.PositionGuid, x.RiskHdr_Fkey },
                        principalTable: "RiskHdr",
                        principalColumns: new[] { "PositionGuid", "RiskHdr_Pkey" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "VentureAgent",
                columns: table => new
                {
                    VentureAgent_Pkey = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VentureAgent_Desc = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Venture_Fkey = table.Column<int>(type: "int", nullable: true),
                    AgentRiskTypeInsideId = table.Column<int>(type: "int", nullable: true),
                    PositionGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Revision = table.Column<long>(type: "bigint", nullable: false),
                    LegacyId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VentureAgent", x => x.VentureAgent_Pkey);
                    table.ForeignKey(
                        name: "FK_VentureAgent_RiskTypeInside_PositionGuid_AgentRiskTypeInsideId",
                        columns: x => new { x.PositionGuid, x.AgentRiskTypeInsideId },
                        principalTable: "RiskTypeInside",
                        principalColumns: new[] { "PositionGuid", "RiskTypeInside_Pkey" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_VentureAgent_Venture_PositionGuid_Venture_Fkey",
                        columns: x => new { x.PositionGuid, x.Venture_Fkey },
                        principalTable: "Venture",
                        principalColumns: new[] { "PositionGuid", "Venture_Pkey" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "VentureControli",
                columns: table => new
                {
                    VentureControli_Pkey = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Venture_Fkey = table.Column<int>(type: "int", nullable: true),
                    VentureControli_Desc = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Comment = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    VentureControliState_Fkey = table.Column<int>(type: "int", nullable: true),
                    Number = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    VentureControliStateDesc = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    Personeli_Fkey = table.Column<int>(type: "int", nullable: true),
                    CreationDate = table.Column<string>(type: "char(10)", unicode: false, fixedLength: true, maxLength: 10, nullable: true),
                    VentureControliType_Fkey = table.Column<int>(type: "int", nullable: true),
                    MainPursuer = table.Column<int>(type: "int", nullable: true),
                    VentureRelationList = table.Column<string>(type: "varchar(300)", unicode: false, maxLength: 300, nullable: true),
                    Duplicated_Fkey = table.Column<int>(type: "int", nullable: true),
                    DateAction = table.Column<string>(type: "char(10)", unicode: false, fixedLength: true, maxLength: 10, nullable: true),
                    TblFormsId = table.Column<int>(type: "int", nullable: true),
                    PositionGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Revision = table.Column<long>(type: "bigint", nullable: false),
                    LegacyId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VentureControli", x => x.VentureControli_Pkey);
                    table.ForeignKey(
                        name: "FK_VentureControli_TblForms_PositionGuid_TblFormsId",
                        columns: x => new { x.PositionGuid, x.TblFormsId },
                        principalTable: "TblForms",
                        principalColumns: new[] { "PositionGuid", "TblForms_Pkey" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_VentureControli_VentureControliState_PositionGuid_VentureControliState_Fkey",
                        columns: x => new { x.PositionGuid, x.VentureControliState_Fkey },
                        principalTable: "VentureControliState",
                        principalColumns: new[] { "PositionGuid", "VentureControliState_Pkey" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_VentureControli_VentureControliType_PositionGuid_VentureControliType_Fkey",
                        columns: x => new { x.PositionGuid, x.VentureControliType_Fkey },
                        principalTable: "VentureControliType",
                        principalColumns: new[] { "PositionGuid", "VentureControliType_Pkey" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_VentureControli_Venture_PositionGuid_Venture_Fkey",
                        columns: x => new { x.PositionGuid, x.Venture_Fkey },
                        principalTable: "Venture",
                        principalColumns: new[] { "PositionGuid", "Venture_Pkey" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "VentureMerge",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Venture_Fkey = table.Column<int>(type: "int", nullable: true),
                    VentureMerge_Fkey = table.Column<int>(type: "int", nullable: true),
                    Personeli_Fkey = table.Column<int>(type: "int", nullable: true),
                    CreationDate = table.Column<string>(type: "char(10)", unicode: false, fixedLength: true, maxLength: 10, nullable: true),
                    lastFlwProcBox_Fkey = table.Column<int>(type: "int", nullable: true),
                    PositionGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Revision = table.Column<long>(type: "bigint", nullable: false),
                    LegacyId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VentureMerge", x => x.ID);
                    table.ForeignKey(
                        name: "FK_VentureMerge_FlwProcessBox_PositionGuid_lastFlwProcBox_Fkey",
                        columns: x => new { x.PositionGuid, x.lastFlwProcBox_Fkey },
                        principalTable: "FlwProcessBox",
                        principalColumns: new[] { "PositionGuid", "FlwProcessBox_Pkey" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_VentureMerge_Venture_PositionGuid_VentureMerge_Fkey",
                        columns: x => new { x.PositionGuid, x.VentureMerge_Fkey },
                        principalTable: "Venture",
                        principalColumns: new[] { "PositionGuid", "Venture_Pkey" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_VentureMerge_Venture_PositionGuid_Venture_Fkey",
                        columns: x => new { x.PositionGuid, x.Venture_Fkey },
                        principalTable: "Venture",
                        principalColumns: new[] { "PositionGuid", "Venture_Pkey" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "VenturePositive",
                columns: table => new
                {
                    VenturePositive_Pkey = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Venture_Fkey = table.Column<int>(type: "int", nullable: true),
                    VenturePositive_Desc = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Venture_Ptype = table.Column<short>(type: "smallint", nullable: true),
                    Personeli_Fkey = table.Column<int>(type: "int", nullable: true),
                    CreationDate = table.Column<string>(type: "char(10)", unicode: false, fixedLength: true, maxLength: 10, nullable: true),
                    PositiveRiskTypeInsideId = table.Column<int>(type: "int", nullable: true),
                    PositionGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Revision = table.Column<long>(type: "bigint", nullable: false),
                    LegacyId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VenturePositive", x => x.VenturePositive_Pkey);
                    table.ForeignKey(
                        name: "FK_VenturePositive_RiskTypeInside_PositionGuid_PositiveRiskTypeInsideId",
                        columns: x => new { x.PositionGuid, x.PositiveRiskTypeInsideId },
                        principalTable: "RiskTypeInside",
                        principalColumns: new[] { "PositionGuid", "RiskTypeInside_Pkey" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_VenturePositive_Venture_PositionGuid_Venture_Fkey",
                        columns: x => new { x.PositionGuid, x.Venture_Fkey },
                        principalTable: "Venture",
                        principalColumns: new[] { "PositionGuid", "Venture_Pkey" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "VentureStrategyImpact",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VentureId = table.Column<int>(type: "int", nullable: true),
                    StrategyId = table.Column<int>(type: "int", nullable: true),
                    ImpactItemId = table.Column<int>(type: "int", nullable: true),
                    PositionGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Revision = table.Column<long>(type: "bigint", nullable: false),
                    LegacyId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VentureStrategyImpact", x => x.Id);
                    table.ForeignKey(
                        name: "FK_VentureStrategyImpact_StraImpactItem_PositionGuid_ImpactItemId",
                        columns: x => new { x.PositionGuid, x.ImpactItemId },
                        principalTable: "StraImpactItem",
                        principalColumns: new[] { "PositionGuid", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_VentureStrategyImpact_Strategies_PositionGuid_StrategyId",
                        columns: x => new { x.PositionGuid, x.StrategyId },
                        principalTable: "Strategies",
                        principalColumns: new[] { "PositionGuid", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_VentureStrategyImpact_Venture_PositionGuid_VentureId",
                        columns: x => new { x.PositionGuid, x.VentureId },
                        principalTable: "Venture",
                        principalColumns: new[] { "PositionGuid", "Venture_Pkey" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "JobHazardsAnalize",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    JobHazardsHdrId = table.Column<int>(type: "int", nullable: true),
                    TblProbabilityId = table.Column<int>(type: "int", nullable: true),
                    IntensityId = table.Column<int>(type: "int", nullable: true),
                    CreationDate = table.Column<string>(type: "char(10)", unicode: false, fixedLength: true, maxLength: 10, nullable: true),
                    Creator = table.Column<int>(type: "int", nullable: true),
                    JobHazardsPeriodId = table.Column<int>(type: "int", nullable: true),
                    TypeSend = table.Column<short>(type: "smallint", nullable: true),
                    PositionGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Revision = table.Column<long>(type: "bigint", nullable: false),
                    LegacyId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JobHazardsAnalize", x => x.Id);
                    table.ForeignKey(
                        name: "FK_JobHazardsAnalize_Intensity_PositionGuid_IntensityId",
                        columns: x => new { x.PositionGuid, x.IntensityId },
                        principalTable: "Intensity",
                        principalColumns: new[] { "PositionGuid", "Intensity_Pkey" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_JobHazardsAnalize_JobHazardsHdr_PositionGuid_JobHazardsHdrId",
                        columns: x => new { x.PositionGuid, x.JobHazardsHdrId },
                        principalTable: "JobHazardsHdr",
                        principalColumns: new[] { "PositionGuid", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_JobHazardsAnalize_JobHazardsPeriod_PositionGuid_JobHazardsPeriodId",
                        columns: x => new { x.PositionGuid, x.JobHazardsPeriodId },
                        principalTable: "JobHazardsPeriod",
                        principalColumns: new[] { "PositionGuid", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_JobHazardsAnalize_Tbl_Probability_PositionGuid_TblProbabilityId",
                        columns: x => new { x.PositionGuid, x.TblProbabilityId },
                        principalTable: "Tbl_Probability",
                        principalColumns: new[] { "PositionGuid", "Probability_Pkey" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "VentureAnalize",
                columns: table => new
                {
                    VentureAnalize_Pkey = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Venture_Fkey = table.Column<int>(type: "int", nullable: true),
                    CreationDate = table.Column<string>(type: "char(10)", unicode: false, fixedLength: true, maxLength: 10, nullable: true),
                    TblProbability_Fkey = table.Column<int>(type: "int", nullable: true),
                    Intensity_Fkey = table.Column<int>(type: "int", nullable: true),
                    Compatibility_Fkey = table.Column<int>(type: "int", nullable: true),
                    Complexity_Fkey = table.Column<int>(type: "int", nullable: true),
                    Imediacy_Fkey = table.Column<int>(type: "int", nullable: true),
                    Durance_Fkey = table.Column<int>(type: "int", nullable: true),
                    Personeli_Fkey = table.Column<int>(type: "int", nullable: true),
                    Impact_Fkey = table.Column<int>(type: "int", nullable: true),
                    VenturePeriod_Fkey = table.Column<int>(type: "int", nullable: true),
                    FlwProcessBox_Fkey = table.Column<int>(type: "int", nullable: true),
                    ProcessDorehHdr_Fkey = table.Column<int>(type: "int", nullable: true),
                    TypeSend = table.Column<short>(type: "smallint", nullable: true),
                    AffectDomainId = table.Column<int>(type: "int", nullable: true),
                    DominoAffectId = table.Column<int>(type: "int", nullable: true),
                    PositionGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Revision = table.Column<long>(type: "bigint", nullable: false),
                    LegacyId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VentureAnalize", x => x.VentureAnalize_Pkey);
                    table.ForeignKey(
                        name: "FK_VentureAnalize_AffectDomain_PositionGuid_AffectDomainId",
                        columns: x => new { x.PositionGuid, x.AffectDomainId },
                        principalTable: "AffectDomain",
                        principalColumns: new[] { "PositionGuid", "AffectDomainId" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_VentureAnalize_Compatibility_PositionGuid_Compatibility_Fkey",
                        columns: x => new { x.PositionGuid, x.Compatibility_Fkey },
                        principalTable: "Compatibility",
                        principalColumns: new[] { "PositionGuid", "Compatibility_Pkey" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_VentureAnalize_Complexity_PositionGuid_Complexity_Fkey",
                        columns: x => new { x.PositionGuid, x.Complexity_Fkey },
                        principalTable: "Complexity",
                        principalColumns: new[] { "PositionGuid", "Complexity_Pkey" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_VentureAnalize_DominoAffect_PositionGuid_DominoAffectId",
                        columns: x => new { x.PositionGuid, x.DominoAffectId },
                        principalTable: "DominoAffect",
                        principalColumns: new[] { "PositionGuid", "DominoAffectId" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_VentureAnalize_Durance_PositionGuid_Durance_Fkey",
                        columns: x => new { x.PositionGuid, x.Durance_Fkey },
                        principalTable: "Durance",
                        principalColumns: new[] { "PositionGuid", "Durance_Pkey" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_VentureAnalize_FlwProcessBox_PositionGuid_FlwProcessBox_Fkey",
                        columns: x => new { x.PositionGuid, x.FlwProcessBox_Fkey },
                        principalTable: "FlwProcessBox",
                        principalColumns: new[] { "PositionGuid", "FlwProcessBox_Pkey" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_VentureAnalize_Imediacy_PositionGuid_Imediacy_Fkey",
                        columns: x => new { x.PositionGuid, x.Imediacy_Fkey },
                        principalTable: "Imediacy",
                        principalColumns: new[] { "PositionGuid", "Imediacy_Pkey" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_VentureAnalize_Impact_PositionGuid_Impact_Fkey",
                        columns: x => new { x.PositionGuid, x.Impact_Fkey },
                        principalTable: "Impact",
                        principalColumns: new[] { "PositionGuid", "Impact_Pkey" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_VentureAnalize_Intensity_PositionGuid_Intensity_Fkey",
                        columns: x => new { x.PositionGuid, x.Intensity_Fkey },
                        principalTable: "Intensity",
                        principalColumns: new[] { "PositionGuid", "Intensity_Pkey" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_VentureAnalize_ProcessDorehHdr_PositionGuid_ProcessDorehHdr_Fkey",
                        columns: x => new { x.PositionGuid, x.ProcessDorehHdr_Fkey },
                        principalTable: "ProcessDorehHdr",
                        principalColumns: new[] { "PositionGuid", "ProcessDorehHdr_Pkey" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_VentureAnalize_Tbl_Probability_PositionGuid_TblProbability_Fkey",
                        columns: x => new { x.PositionGuid, x.TblProbability_Fkey },
                        principalTable: "Tbl_Probability",
                        principalColumns: new[] { "PositionGuid", "Probability_Pkey" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_VentureAnalize_VenturePeriod_PositionGuid_VenturePeriod_Fkey",
                        columns: x => new { x.PositionGuid, x.VenturePeriod_Fkey },
                        principalTable: "VenturePeriod",
                        principalColumns: new[] { "PositionGuid", "VenturePeriod_Pkey" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_VentureAnalize_Venture_PositionGuid_Venture_Fkey",
                        columns: x => new { x.PositionGuid, x.Venture_Fkey },
                        principalTable: "Venture",
                        principalColumns: new[] { "PositionGuid", "Venture_Pkey" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ControlHdr",
                columns: table => new
                {
                    ControlHdr_Pkey = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Personeli_Fkey = table.Column<int>(type: "int", nullable: true),
                    ControlHdr_Date = table.Column<string>(type: "char(10)", unicode: false, fixedLength: true, maxLength: 10, nullable: true),
                    Project_Fkey = table.Column<int>(type: "int", nullable: true),
                    FlwProcessBox_Fkey = table.Column<int>(type: "int", nullable: true),
                    ProcessDorehHdr_Fkey = table.Column<int>(type: "int", nullable: true),
                    ControlHdr_Number = table.Column<int>(type: "int", nullable: true),
                    RiskDtl_Fkey = table.Column<int>(type: "int", nullable: true),
                    RiskHdr_Fkey = table.Column<int>(type: "int", nullable: true),
                    PositionGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Revision = table.Column<long>(type: "bigint", nullable: false),
                    LegacyId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ControlHdr", x => x.ControlHdr_Pkey);
                    table.UniqueConstraint("AK_ControlHdr_PositionGuid_ControlHdr_Pkey", x => new { x.PositionGuid, x.ControlHdr_Pkey });
                    table.ForeignKey(
                        name: "FK_ControlHdr_FlwProcessBox_PositionGuid_FlwProcessBox_Fkey",
                        columns: x => new { x.PositionGuid, x.FlwProcessBox_Fkey },
                        principalTable: "FlwProcessBox",
                        principalColumns: new[] { "PositionGuid", "FlwProcessBox_Pkey" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ControlHdr_ProcessDorehHdr_PositionGuid_ProcessDorehHdr_Fkey",
                        columns: x => new { x.PositionGuid, x.ProcessDorehHdr_Fkey },
                        principalTable: "ProcessDorehHdr",
                        principalColumns: new[] { "PositionGuid", "ProcessDorehHdr_Pkey" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ControlHdr_RiskDtl_PositionGuid_RiskDtl_Fkey",
                        columns: x => new { x.PositionGuid, x.RiskDtl_Fkey },
                        principalTable: "RiskDtl",
                        principalColumns: new[] { "PositionGuid", "RiskDtl_Pkey" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ControlHdr_RiskHdr_PositionGuid_RiskHdr_Fkey",
                        columns: x => new { x.PositionGuid, x.RiskHdr_Fkey },
                        principalTable: "RiskHdr",
                        principalColumns: new[] { "PositionGuid", "RiskHdr_Pkey" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "IdentityHdr",
                columns: table => new
                {
                    IdentityHdr_Pkey = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RiskDtl_Fkey = table.Column<int>(type: "int", nullable: true),
                    RiskHdr_Fkey = table.Column<int>(type: "int", nullable: true),
                    IdentityHdr_LocationType = table.Column<short>(type: "smallint", nullable: true),
                    IdentityHdr_Comment = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    IdentityHdr_TimeRisk = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    IdentityHdr_Identity = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    IdentityHdr_Date = table.Column<string>(type: "char(10)", unicode: false, fixedLength: true, maxLength: 10, nullable: true),
                    RiskTypeInside_ListFkey = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: true),
                    Personeli_Fkey = table.Column<int>(type: "int", nullable: true),
                    RiskTypeInside_ListRoykardFkey = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: true),
                    RiskTypeInside_Fkey = table.Column<int>(type: "int", nullable: true),
                    PositionGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Revision = table.Column<long>(type: "bigint", nullable: false),
                    LegacyId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IdentityHdr", x => x.IdentityHdr_Pkey);
                    table.UniqueConstraint("AK_IdentityHdr_PositionGuid_IdentityHdr_Pkey", x => new { x.PositionGuid, x.IdentityHdr_Pkey });
                    table.ForeignKey(
                        name: "FK_IdentityHdr_RiskDtl_PositionGuid_RiskDtl_Fkey",
                        columns: x => new { x.PositionGuid, x.RiskDtl_Fkey },
                        principalTable: "RiskDtl",
                        principalColumns: new[] { "PositionGuid", "RiskDtl_Pkey" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_IdentityHdr_RiskHdr_PositionGuid_RiskHdr_Fkey",
                        columns: x => new { x.PositionGuid, x.RiskHdr_Fkey },
                        principalTable: "RiskHdr",
                        principalColumns: new[] { "PositionGuid", "RiskHdr_Pkey" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_IdentityHdr_RiskTypeInside_PositionGuid_RiskTypeInside_Fkey",
                        columns: x => new { x.PositionGuid, x.RiskTypeInside_Fkey },
                        principalTable: "RiskTypeInside",
                        principalColumns: new[] { "PositionGuid", "RiskTypeInside_Pkey" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RiskActions",
                columns: table => new
                {
                    RiskActions_Pkey = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RiskActions_Desc = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    RiskDtl_Fkey = table.Column<int>(type: "int", nullable: true),
                    RiskActions_State = table.Column<short>(type: "smallint", nullable: true),
                    PositionGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Revision = table.Column<long>(type: "bigint", nullable: false),
                    LegacyId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RiskActions", x => x.RiskActions_Pkey);
                    table.ForeignKey(
                        name: "FK_RiskActions_RiskDtl_PositionGuid_RiskDtl_Fkey",
                        columns: x => new { x.PositionGuid, x.RiskDtl_Fkey },
                        principalTable: "RiskDtl",
                        principalColumns: new[] { "PositionGuid", "RiskDtl_Pkey" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ControlDtl",
                columns: table => new
                {
                    ControlDtl_Pkey = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ControlHdr_Fkey = table.Column<int>(type: "int", nullable: true),
                    ControlDtl_StartDate = table.Column<string>(type: "char(10)", unicode: false, fixedLength: true, maxLength: 10, nullable: true),
                    ControlDtl_EndDate = table.Column<string>(type: "char(10)", unicode: false, fixedLength: true, maxLength: 10, nullable: true),
                    ProjectDtl_Fkey = table.Column<int>(type: "int", nullable: true),
                    ControlDtl_Desc = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    ControlDtl_Manabe = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    PersonelExecute_Fkey = table.Column<int>(type: "int", nullable: true),
                    PositionGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Revision = table.Column<long>(type: "bigint", nullable: false),
                    LegacyId = table.Column<int>(type: "int", nullable: true),
                    ExecutorPositionGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ControlDtl", x => x.ControlDtl_Pkey);
                    table.ForeignKey(
                        name: "FK_ControlDtl_ControlHdr_PositionGuid_ControlHdr_Fkey",
                        columns: x => new { x.PositionGuid, x.ControlHdr_Fkey },
                        principalTable: "ControlHdr",
                        principalColumns: new[] { "PositionGuid", "ControlHdr_Pkey" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "IdentityComControl",
                columns: table => new
                {
                    IdentityComControl_Pkey = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdentityComControl_Desc = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    IdentityHdr_Fkey = table.Column<int>(type: "int", nullable: true),
                    PositionGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Revision = table.Column<long>(type: "bigint", nullable: false),
                    LegacyId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IdentityComControl", x => x.IdentityComControl_Pkey);
                    table.ForeignKey(
                        name: "FK_IdentityComControl_IdentityHdr_PositionGuid_IdentityHdr_Fkey",
                        columns: x => new { x.PositionGuid, x.IdentityHdr_Fkey },
                        principalTable: "IdentityHdr",
                        principalColumns: new[] { "PositionGuid", "IdentityHdr_Pkey" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "IdentityComManage",
                columns: table => new
                {
                    IdentityComManage_Pkey = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdentityComManage_Desc = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    IdentityHdr_Fkey = table.Column<int>(type: "int", nullable: true),
                    PositionGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Guid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Revision = table.Column<long>(type: "bigint", nullable: false),
                    LegacyId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IdentityComManage", x => x.IdentityComManage_Pkey);
                    table.ForeignKey(
                        name: "FK_IdentityComManage_IdentityHdr_PositionGuid_IdentityHdr_Fkey",
                        columns: x => new { x.PositionGuid, x.IdentityHdr_Fkey },
                        principalTable: "IdentityHdr",
                        principalColumns: new[] { "PositionGuid", "IdentityHdr_Pkey" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AccessRiskForms_Guid",
                table: "AccessRiskForms",
                column: "Guid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AccessRiskForms_PositionGuid_LegacyId",
                table: "AccessRiskForms",
                columns: new[] { "PositionGuid", "LegacyId" },
                unique: true,
                filter: "[LegacyId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AccessRiskForms_PositionGuid_RiskForms_Fkey",
                table: "AccessRiskForms",
                columns: new[] { "PositionGuid", "RiskForms_Fkey" },
                unique: true,
                filter: "[RiskForms_Fkey] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AffectDomain_Guid",
                table: "AffectDomain",
                column: "Guid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AffectDomain_PositionGuid_LegacyId",
                table: "AffectDomain",
                columns: new[] { "PositionGuid", "LegacyId" },
                unique: true,
                filter: "[LegacyId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Approach_Guid",
                table: "Approach",
                column: "Guid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Approach_PositionGuid_LegacyId",
                table: "Approach",
                columns: new[] { "PositionGuid", "LegacyId" },
                unique: true,
                filter: "[LegacyId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_BookInfoDtl_Guid",
                table: "BookInfoDtl",
                column: "Guid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_BookInfoDtl_PositionGuid_BookInfoHdr_Fkey",
                table: "BookInfoDtl",
                columns: new[] { "PositionGuid", "BookInfoHdr_Fkey" });

            migrationBuilder.CreateIndex(
                name: "IX_BookInfoDtl_PositionGuid_Chemical_Fkey",
                table: "BookInfoDtl",
                columns: new[] { "PositionGuid", "Chemical_Fkey" });

            migrationBuilder.CreateIndex(
                name: "IX_BookInfoDtl_PositionGuid_LegacyId",
                table: "BookInfoDtl",
                columns: new[] { "PositionGuid", "LegacyId" },
                unique: true,
                filter: "[LegacyId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_BookInfoHdr_Guid",
                table: "BookInfoHdr",
                column: "Guid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_BookInfoHdr_PositionGuid_LegacyId",
                table: "BookInfoHdr",
                columns: new[] { "PositionGuid", "LegacyId" },
                unique: true,
                filter: "[LegacyId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_BookInfoText_Guid",
                table: "BookInfoText",
                column: "Guid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_BookInfoText_PositionGuid_BookInfoDtl_Fkey",
                table: "BookInfoText",
                columns: new[] { "PositionGuid", "BookInfoDtl_Fkey" });

            migrationBuilder.CreateIndex(
                name: "IX_BookInfoText_PositionGuid_LegacyId",
                table: "BookInfoText",
                columns: new[] { "PositionGuid", "LegacyId" },
                unique: true,
                filter: "[LegacyId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Chemical_Guid",
                table: "Chemical",
                column: "Guid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Chemical_PositionGuid_LegacyId",
                table: "Chemical",
                columns: new[] { "PositionGuid", "LegacyId" },
                unique: true,
                filter: "[LegacyId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Compatibility_Guid",
                table: "Compatibility",
                column: "Guid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Compatibility_PositionGuid_LegacyId",
                table: "Compatibility",
                columns: new[] { "PositionGuid", "LegacyId" },
                unique: true,
                filter: "[LegacyId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Compatibility_PositionGuid_VentureColumnNameId",
                table: "Compatibility",
                columns: new[] { "PositionGuid", "VentureColumnNameId" });

            migrationBuilder.CreateIndex(
                name: "IX_Complexity_Guid",
                table: "Complexity",
                column: "Guid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Complexity_PositionGuid_LegacyId",
                table: "Complexity",
                columns: new[] { "PositionGuid", "LegacyId" },
                unique: true,
                filter: "[LegacyId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Config_Guid",
                table: "Config",
                column: "Guid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Config_PositionGuid_LegacyId",
                table: "Config",
                columns: new[] { "PositionGuid", "LegacyId" },
                unique: true,
                filter: "[LegacyId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_ConfigDisplay_Guid",
                table: "ConfigDisplay",
                column: "Guid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ConfigDisplay_PositionGuid_LegacyId",
                table: "ConfigDisplay",
                columns: new[] { "PositionGuid", "LegacyId" },
                unique: true,
                filter: "[LegacyId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_ControlDtl_Guid",
                table: "ControlDtl",
                column: "Guid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ControlDtl_PositionGuid_ControlHdr_Fkey",
                table: "ControlDtl",
                columns: new[] { "PositionGuid", "ControlHdr_Fkey" });

            migrationBuilder.CreateIndex(
                name: "IX_ControlDtl_PositionGuid_LegacyId",
                table: "ControlDtl",
                columns: new[] { "PositionGuid", "LegacyId" },
                unique: true,
                filter: "[LegacyId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_ControlHdr_Guid",
                table: "ControlHdr",
                column: "Guid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ControlHdr_PositionGuid_FlwProcessBox_Fkey",
                table: "ControlHdr",
                columns: new[] { "PositionGuid", "FlwProcessBox_Fkey" });

            migrationBuilder.CreateIndex(
                name: "IX_ControlHdr_PositionGuid_LegacyId",
                table: "ControlHdr",
                columns: new[] { "PositionGuid", "LegacyId" },
                unique: true,
                filter: "[LegacyId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_ControlHdr_PositionGuid_ProcessDorehHdr_Fkey",
                table: "ControlHdr",
                columns: new[] { "PositionGuid", "ProcessDorehHdr_Fkey" });

            migrationBuilder.CreateIndex(
                name: "IX_ControlHdr_PositionGuid_RiskDtl_Fkey",
                table: "ControlHdr",
                columns: new[] { "PositionGuid", "RiskDtl_Fkey" });

            migrationBuilder.CreateIndex(
                name: "IX_ControlHdr_PositionGuid_RiskHdr_Fkey",
                table: "ControlHdr",
                columns: new[] { "PositionGuid", "RiskHdr_Fkey" });

            migrationBuilder.CreateIndex(
                name: "IX_DocParagraph_Guid",
                table: "DocParagraph",
                column: "Guid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DocParagraph_PositionGuid_LegacyId",
                table: "DocParagraph",
                columns: new[] { "PositionGuid", "LegacyId" },
                unique: true,
                filter: "[LegacyId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_DominoAffect_Guid",
                table: "DominoAffect",
                column: "Guid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DominoAffect_PositionGuid_LegacyId",
                table: "DominoAffect",
                columns: new[] { "PositionGuid", "LegacyId" },
                unique: true,
                filter: "[LegacyId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_DtlStructure_Guid",
                table: "DtlStructure",
                column: "Guid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DtlStructure_PositionGuid_HdrStructure_Fkey",
                table: "DtlStructure",
                columns: new[] { "PositionGuid", "HdrStructure_Fkey" });

            migrationBuilder.CreateIndex(
                name: "IX_DtlStructure_PositionGuid_LegacyId",
                table: "DtlStructure",
                columns: new[] { "PositionGuid", "LegacyId" },
                unique: true,
                filter: "[LegacyId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Durance_Guid",
                table: "Durance",
                column: "Guid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Durance_PositionGuid_LegacyId",
                table: "Durance",
                columns: new[] { "PositionGuid", "LegacyId" },
                unique: true,
                filter: "[LegacyId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_EnvActivity_Guid",
                table: "EnvActivity",
                column: "Guid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_EnvActivity_PositionGuid_LegacyId",
                table: "EnvActivity",
                columns: new[] { "PositionGuid", "LegacyId" },
                unique: true,
                filter: "[LegacyId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_EnvEffects_Guid",
                table: "EnvEffects",
                column: "Guid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_EnvEffects_PositionGuid_LegacyId",
                table: "EnvEffects",
                columns: new[] { "PositionGuid", "LegacyId" },
                unique: true,
                filter: "[LegacyId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_EnvEffectsList_Guid",
                table: "EnvEffectsList",
                column: "Guid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_EnvEffectsList_PositionGuid_EnvFeatureAndEffectsDtl_Fkey",
                table: "EnvEffectsList",
                columns: new[] { "PositionGuid", "EnvFeatureAndEffectsDtl_Fkey" });

            migrationBuilder.CreateIndex(
                name: "IX_EnvEffectsList_PositionGuid_LegacyId",
                table: "EnvEffectsList",
                columns: new[] { "PositionGuid", "LegacyId" },
                unique: true,
                filter: "[LegacyId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_EnvFeature_Guid",
                table: "EnvFeature",
                column: "Guid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_EnvFeature_PositionGuid_LegacyId",
                table: "EnvFeature",
                columns: new[] { "PositionGuid", "LegacyId" },
                unique: true,
                filter: "[LegacyId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_EnvFeatureAndEffectsDtl_Guid",
                table: "EnvFeatureAndEffectsDtl",
                column: "Guid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_EnvFeatureAndEffectsDtl_PositionGuid_EnvActivity_Fkey",
                table: "EnvFeatureAndEffectsDtl",
                columns: new[] { "PositionGuid", "EnvActivity_Fkey" });

            migrationBuilder.CreateIndex(
                name: "IX_EnvFeatureAndEffectsDtl_PositionGuid_EnvFeatureAndEffectsHdr_Fkey",
                table: "EnvFeatureAndEffectsDtl",
                columns: new[] { "PositionGuid", "EnvFeatureAndEffectsHdr_Fkey" });

            migrationBuilder.CreateIndex(
                name: "IX_EnvFeatureAndEffectsDtl_PositionGuid_LegacyId",
                table: "EnvFeatureAndEffectsDtl",
                columns: new[] { "PositionGuid", "LegacyId" },
                unique: true,
                filter: "[LegacyId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_EnvFeatureAndEffectsHdr_Guid",
                table: "EnvFeatureAndEffectsHdr",
                column: "Guid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_EnvFeatureAndEffectsHdr_PositionGuid_LegacyId",
                table: "EnvFeatureAndEffectsHdr",
                columns: new[] { "PositionGuid", "LegacyId" },
                unique: true,
                filter: "[LegacyId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_EnvFeatureDefault_Guid",
                table: "EnvFeatureDefault",
                column: "Guid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_EnvFeatureDefault_PositionGuid_LegacyId",
                table: "EnvFeatureDefault",
                columns: new[] { "PositionGuid", "LegacyId" },
                unique: true,
                filter: "[LegacyId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_EnvTemplateActivity_Guid",
                table: "EnvTemplateActivity",
                column: "Guid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_EnvTemplateActivity_PositionGuid_EnvActivity_Fkey",
                table: "EnvTemplateActivity",
                columns: new[] { "PositionGuid", "EnvActivity_Fkey" });

            migrationBuilder.CreateIndex(
                name: "IX_EnvTemplateActivity_PositionGuid_EnvTemplateOffice_Fkey",
                table: "EnvTemplateActivity",
                columns: new[] { "PositionGuid", "EnvTemplateOffice_Fkey" });

            migrationBuilder.CreateIndex(
                name: "IX_EnvTemplateActivity_PositionGuid_LegacyId",
                table: "EnvTemplateActivity",
                columns: new[] { "PositionGuid", "LegacyId" },
                unique: true,
                filter: "[LegacyId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_EnvTemplateFeature_Guid",
                table: "EnvTemplateFeature",
                column: "Guid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_EnvTemplateFeature_PositionGuid_EnvTemplateActivity_Fkey",
                table: "EnvTemplateFeature",
                columns: new[] { "PositionGuid", "EnvTemplateActivity_Fkey" });

            migrationBuilder.CreateIndex(
                name: "IX_EnvTemplateFeature_PositionGuid_LegacyId",
                table: "EnvTemplateFeature",
                columns: new[] { "PositionGuid", "LegacyId" },
                unique: true,
                filter: "[LegacyId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_EnvTemplateOffice_Guid",
                table: "EnvTemplateOffice",
                column: "Guid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_EnvTemplateOffice_PositionGuid_LegacyId",
                table: "EnvTemplateOffice",
                columns: new[] { "PositionGuid", "LegacyId" },
                unique: true,
                filter: "[LegacyId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_FlwProcessBox_Guid",
                table: "FlwProcessBox",
                column: "Guid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_FlwProcessBox_PositionGuid_LegacyId",
                table: "FlwProcessBox",
                columns: new[] { "PositionGuid", "LegacyId" },
                unique: true,
                filter: "[LegacyId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_ForceRisk_Guid",
                table: "ForceRisk",
                column: "Guid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ForceRisk_PositionGuid_Approach_Fkey",
                table: "ForceRisk",
                columns: new[] { "PositionGuid", "Approach_Fkey" });

            migrationBuilder.CreateIndex(
                name: "IX_ForceRisk_PositionGuid_LegacyId",
                table: "ForceRisk",
                columns: new[] { "PositionGuid", "LegacyId" },
                unique: true,
                filter: "[LegacyId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_GradeRisk_Guid",
                table: "GradeRisk",
                column: "Guid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_GradeRisk_PositionGuid_Consequence_Fkey",
                table: "GradeRisk",
                columns: new[] { "PositionGuid", "Consequence_Fkey" });

            migrationBuilder.CreateIndex(
                name: "IX_GradeRisk_PositionGuid_ForceRisk_Fkey",
                table: "GradeRisk",
                columns: new[] { "PositionGuid", "ForceRisk_Fkey" });

            migrationBuilder.CreateIndex(
                name: "IX_GradeRisk_PositionGuid_LegacyId",
                table: "GradeRisk",
                columns: new[] { "PositionGuid", "LegacyId" },
                unique: true,
                filter: "[LegacyId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_GradeRisk_PositionGuid_Probability_Fkey_Consequence_Fkey",
                table: "GradeRisk",
                columns: new[] { "PositionGuid", "Probability_Fkey", "Consequence_Fkey" },
                unique: true,
                filter: "[Probability_Fkey] IS NOT NULL AND [Consequence_Fkey] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_HazarsType_Guid",
                table: "HazarsType",
                column: "Guid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_HazarsType_PositionGuid_LegacyId",
                table: "HazarsType",
                columns: new[] { "PositionGuid", "LegacyId" },
                unique: true,
                filter: "[LegacyId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_HdrStructure_Guid",
                table: "HdrStructure",
                column: "Guid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_HdrStructure_PositionGuid_LegacyId",
                table: "HdrStructure",
                columns: new[] { "PositionGuid", "LegacyId" },
                unique: true,
                filter: "[LegacyId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_IdentityComControl_Guid",
                table: "IdentityComControl",
                column: "Guid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_IdentityComControl_PositionGuid_IdentityHdr_Fkey",
                table: "IdentityComControl",
                columns: new[] { "PositionGuid", "IdentityHdr_Fkey" });

            migrationBuilder.CreateIndex(
                name: "IX_IdentityComControl_PositionGuid_LegacyId",
                table: "IdentityComControl",
                columns: new[] { "PositionGuid", "LegacyId" },
                unique: true,
                filter: "[LegacyId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_IdentityComManage_Guid",
                table: "IdentityComManage",
                column: "Guid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_IdentityComManage_PositionGuid_IdentityHdr_Fkey",
                table: "IdentityComManage",
                columns: new[] { "PositionGuid", "IdentityHdr_Fkey" });

            migrationBuilder.CreateIndex(
                name: "IX_IdentityComManage_PositionGuid_LegacyId",
                table: "IdentityComManage",
                columns: new[] { "PositionGuid", "LegacyId" },
                unique: true,
                filter: "[LegacyId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_IdentityHdr_Guid",
                table: "IdentityHdr",
                column: "Guid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_IdentityHdr_PositionGuid_LegacyId",
                table: "IdentityHdr",
                columns: new[] { "PositionGuid", "LegacyId" },
                unique: true,
                filter: "[LegacyId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_IdentityHdr_PositionGuid_RiskDtl_Fkey",
                table: "IdentityHdr",
                columns: new[] { "PositionGuid", "RiskDtl_Fkey" });

            migrationBuilder.CreateIndex(
                name: "IX_IdentityHdr_PositionGuid_RiskHdr_Fkey",
                table: "IdentityHdr",
                columns: new[] { "PositionGuid", "RiskHdr_Fkey" });

            migrationBuilder.CreateIndex(
                name: "IX_IdentityHdr_PositionGuid_RiskTypeInside_Fkey",
                table: "IdentityHdr",
                columns: new[] { "PositionGuid", "RiskTypeInside_Fkey" });

            migrationBuilder.CreateIndex(
                name: "IX_Imediacy_Guid",
                table: "Imediacy",
                column: "Guid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Imediacy_PositionGuid_LegacyId",
                table: "Imediacy",
                columns: new[] { "PositionGuid", "LegacyId" },
                unique: true,
                filter: "[LegacyId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Impact_Guid",
                table: "Impact",
                column: "Guid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Impact_PositionGuid_LegacyId",
                table: "Impact",
                columns: new[] { "PositionGuid", "LegacyId" },
                unique: true,
                filter: "[LegacyId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Intensity_Guid",
                table: "Intensity",
                column: "Guid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Intensity_PositionGuid_LegacyId",
                table: "Intensity",
                columns: new[] { "PositionGuid", "LegacyId" },
                unique: true,
                filter: "[LegacyId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Intensity_PositionGuid_VentureColumnNameId",
                table: "Intensity",
                columns: new[] { "PositionGuid", "VentureColumnNameId" });

            migrationBuilder.CreateIndex(
                name: "IX_JobHazardsAgent_Guid",
                table: "JobHazardsAgent",
                column: "Guid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_JobHazardsAgent_PositionGuid_JobHazardsHdrId",
                table: "JobHazardsAgent",
                columns: new[] { "PositionGuid", "JobHazardsHdrId" });

            migrationBuilder.CreateIndex(
                name: "IX_JobHazardsAgent_PositionGuid_LegacyId",
                table: "JobHazardsAgent",
                columns: new[] { "PositionGuid", "LegacyId" },
                unique: true,
                filter: "[LegacyId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_JobHazardsAnalize_Guid",
                table: "JobHazardsAnalize",
                column: "Guid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_JobHazardsAnalize_PositionGuid_IntensityId",
                table: "JobHazardsAnalize",
                columns: new[] { "PositionGuid", "IntensityId" });

            migrationBuilder.CreateIndex(
                name: "IX_JobHazardsAnalize_PositionGuid_JobHazardsHdrId",
                table: "JobHazardsAnalize",
                columns: new[] { "PositionGuid", "JobHazardsHdrId" });

            migrationBuilder.CreateIndex(
                name: "IX_JobHazardsAnalize_PositionGuid_JobHazardsPeriodId",
                table: "JobHazardsAnalize",
                columns: new[] { "PositionGuid", "JobHazardsPeriodId" });

            migrationBuilder.CreateIndex(
                name: "IX_JobHazardsAnalize_PositionGuid_LegacyId",
                table: "JobHazardsAnalize",
                columns: new[] { "PositionGuid", "LegacyId" },
                unique: true,
                filter: "[LegacyId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_JobHazardsAnalize_PositionGuid_TblProbabilityId",
                table: "JobHazardsAnalize",
                columns: new[] { "PositionGuid", "TblProbabilityId" });

            migrationBuilder.CreateIndex(
                name: "IX_JobHazardsHdr_Guid",
                table: "JobHazardsHdr",
                column: "Guid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_JobHazardsHdr_PositionGuid_FlwProcBoxId",
                table: "JobHazardsHdr",
                columns: new[] { "PositionGuid", "FlwProcBoxId" });

            migrationBuilder.CreateIndex(
                name: "IX_JobHazardsHdr_PositionGuid_HazarsTypeId",
                table: "JobHazardsHdr",
                columns: new[] { "PositionGuid", "HazarsTypeId" });

            migrationBuilder.CreateIndex(
                name: "IX_JobHazardsHdr_PositionGuid_JobHazardsPeriodId",
                table: "JobHazardsHdr",
                columns: new[] { "PositionGuid", "JobHazardsPeriodId" });

            migrationBuilder.CreateIndex(
                name: "IX_JobHazardsHdr_PositionGuid_LegacyId",
                table: "JobHazardsHdr",
                columns: new[] { "PositionGuid", "LegacyId" },
                unique: true,
                filter: "[LegacyId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_JobHazardsHdr_PositionGuid_ProcessDorehHdrId",
                table: "JobHazardsHdr",
                columns: new[] { "PositionGuid", "ProcessDorehHdrId" });

            migrationBuilder.CreateIndex(
                name: "IX_JobHazardsPeriod_Guid",
                table: "JobHazardsPeriod",
                column: "Guid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_JobHazardsPeriod_PositionGuid_LegacyId",
                table: "JobHazardsPeriod",
                columns: new[] { "PositionGuid", "LegacyId" },
                unique: true,
                filter: "[LegacyId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_ParameterFeatureEffects_Guid",
                table: "ParameterFeatureEffects",
                column: "Guid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ParameterFeatureEffects_PositionGuid_LegacyId",
                table: "ParameterFeatureEffects",
                columns: new[] { "PositionGuid", "LegacyId" },
                unique: true,
                filter: "[LegacyId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_ProcessDorehDtl_Guid",
                table: "ProcessDorehDtl",
                column: "Guid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProcessDorehDtl_PositionGuid_FlwProcessBox_Fkey",
                table: "ProcessDorehDtl",
                columns: new[] { "PositionGuid", "FlwProcessBox_Fkey" });

            migrationBuilder.CreateIndex(
                name: "IX_ProcessDorehDtl_PositionGuid_LegacyId",
                table: "ProcessDorehDtl",
                columns: new[] { "PositionGuid", "LegacyId" },
                unique: true,
                filter: "[LegacyId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_ProcessDorehDtl_PositionGuid_ProcessDorehHdr_Fkey",
                table: "ProcessDorehDtl",
                columns: new[] { "PositionGuid", "ProcessDorehHdr_Fkey" });

            migrationBuilder.CreateIndex(
                name: "IX_ProcessDorehHdr_Guid",
                table: "ProcessDorehHdr",
                column: "Guid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProcessDorehHdr_PositionGuid_LegacyId",
                table: "ProcessDorehHdr",
                columns: new[] { "PositionGuid", "LegacyId" },
                unique: true,
                filter: "[LegacyId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_ProcessDorehHdr_PositionGuid_TblForms_Fkey",
                table: "ProcessDorehHdr",
                columns: new[] { "PositionGuid", "TblForms_Fkey" });

            migrationBuilder.CreateIndex(
                name: "IX_QFeatureEffects_Guid",
                table: "QFeatureEffects",
                column: "Guid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_QFeatureEffects_PositionGuid_EnvFeatureAndEffectsDtlId",
                table: "QFeatureEffects",
                columns: new[] { "PositionGuid", "EnvFeatureAndEffectsDtlId" });

            migrationBuilder.CreateIndex(
                name: "IX_QFeatureEffects_PositionGuid_LegacyId",
                table: "QFeatureEffects",
                columns: new[] { "PositionGuid", "LegacyId" },
                unique: true,
                filter: "[LegacyId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_QFeatureEffects_PositionGuid_ParameterFeatureEffectsId",
                table: "QFeatureEffects",
                columns: new[] { "PositionGuid", "ParameterFeatureEffectsId" });

            migrationBuilder.CreateIndex(
                name: "IX_RelationOfficeVenture_Guid",
                table: "RelationOfficeVenture",
                column: "Guid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RelationOfficeVenture_PositionGuid_LegacyId",
                table: "RelationOfficeVenture",
                columns: new[] { "PositionGuid", "LegacyId" },
                unique: true,
                filter: "[LegacyId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_RelationOfficeVenture_PositionGuid_RelationPersVenture_Fkey",
                table: "RelationOfficeVenture",
                columns: new[] { "PositionGuid", "RelationPersVenture_Fkey" });

            migrationBuilder.CreateIndex(
                name: "IX_RelationPersVenture_Guid",
                table: "RelationPersVenture",
                column: "Guid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RelationPersVenture_PositionGuid_LegacyId",
                table: "RelationPersVenture",
                columns: new[] { "PositionGuid", "LegacyId" },
                unique: true,
                filter: "[LegacyId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_RiskActions_Guid",
                table: "RiskActions",
                column: "Guid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RiskActions_PositionGuid_LegacyId",
                table: "RiskActions",
                columns: new[] { "PositionGuid", "LegacyId" },
                unique: true,
                filter: "[LegacyId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_RiskActions_PositionGuid_RiskDtl_Fkey",
                table: "RiskActions",
                columns: new[] { "PositionGuid", "RiskDtl_Fkey" });

            migrationBuilder.CreateIndex(
                name: "IX_RiskAnalize_Guid",
                table: "RiskAnalize",
                column: "Guid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RiskAnalize_PositionGuid_Consequence_Fkey",
                table: "RiskAnalize",
                columns: new[] { "PositionGuid", "Consequence_Fkey" });

            migrationBuilder.CreateIndex(
                name: "IX_RiskAnalize_PositionGuid_FlwProcessBox_Fkey",
                table: "RiskAnalize",
                columns: new[] { "PositionGuid", "FlwProcessBox_Fkey" });

            migrationBuilder.CreateIndex(
                name: "IX_RiskAnalize_PositionGuid_LegacyId",
                table: "RiskAnalize",
                columns: new[] { "PositionGuid", "LegacyId" },
                unique: true,
                filter: "[LegacyId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_RiskAnalize_PositionGuid_Probability_Fkey",
                table: "RiskAnalize",
                columns: new[] { "PositionGuid", "Probability_Fkey" });

            migrationBuilder.CreateIndex(
                name: "IX_RiskAnalize_PositionGuid_ProcessDorehHdr_Fkey",
                table: "RiskAnalize",
                columns: new[] { "PositionGuid", "ProcessDorehHdr_Fkey" });

            migrationBuilder.CreateIndex(
                name: "IX_RiskAnalize_PositionGuid_RiskMain_Fkey",
                table: "RiskAnalize",
                columns: new[] { "PositionGuid", "RiskMain_Fkey" });

            migrationBuilder.CreateIndex(
                name: "IX_RiskAnalizeLog_Guid",
                table: "RiskAnalizeLog",
                column: "Guid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RiskAnalizeLog_PositionGuid_Consequence_AfterFkey",
                table: "RiskAnalizeLog",
                columns: new[] { "PositionGuid", "Consequence_AfterFkey" });

            migrationBuilder.CreateIndex(
                name: "IX_RiskAnalizeLog_PositionGuid_Consequence_BeforeFkey",
                table: "RiskAnalizeLog",
                columns: new[] { "PositionGuid", "Consequence_BeforeFkey" });

            migrationBuilder.CreateIndex(
                name: "IX_RiskAnalizeLog_PositionGuid_FlwProcessBox_Fkey",
                table: "RiskAnalizeLog",
                columns: new[] { "PositionGuid", "FlwProcessBox_Fkey" });

            migrationBuilder.CreateIndex(
                name: "IX_RiskAnalizeLog_PositionGuid_LegacyId",
                table: "RiskAnalizeLog",
                columns: new[] { "PositionGuid", "LegacyId" },
                unique: true,
                filter: "[LegacyId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_RiskAnalizeLog_PositionGuid_Probability_BeforeFkey",
                table: "RiskAnalizeLog",
                columns: new[] { "PositionGuid", "Probability_BeforeFkey" });

            migrationBuilder.CreateIndex(
                name: "IX_RiskAnalizeLog_PositionGuid_ProcessDorehHdr_Fkey",
                table: "RiskAnalizeLog",
                columns: new[] { "PositionGuid", "ProcessDorehHdr_Fkey" });

            migrationBuilder.CreateIndex(
                name: "IX_RiskAnalizeLog_PositionGuid_RiskAnalize_Fkey",
                table: "RiskAnalizeLog",
                columns: new[] { "PositionGuid", "RiskAnalize_Fkey" });

            migrationBuilder.CreateIndex(
                name: "IX_RiskAnalizeLog_PositionGuid_RiskMain_Fkey",
                table: "RiskAnalizeLog",
                columns: new[] { "PositionGuid", "RiskMain_Fkey" });

            migrationBuilder.CreateIndex(
                name: "IX_RiskControl_Guid",
                table: "RiskControl",
                column: "Guid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RiskControl_PositionGuid_LegacyId",
                table: "RiskControl",
                columns: new[] { "PositionGuid", "LegacyId" },
                unique: true,
                filter: "[LegacyId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_RiskControl_PositionGuid_RiskAnalize_Fkey",
                table: "RiskControl",
                columns: new[] { "PositionGuid", "RiskAnalize_Fkey" });

            migrationBuilder.CreateIndex(
                name: "IX_RiskControl_PositionGuid_RiskMain_Fkey",
                table: "RiskControl",
                columns: new[] { "PositionGuid", "RiskMain_Fkey" });

            migrationBuilder.CreateIndex(
                name: "IX_RiskDtl_Guid",
                table: "RiskDtl",
                column: "Guid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RiskDtl_PositionGuid_Consequence_Fkey",
                table: "RiskDtl",
                columns: new[] { "PositionGuid", "Consequence_Fkey" });

            migrationBuilder.CreateIndex(
                name: "IX_RiskDtl_PositionGuid_LegacyId",
                table: "RiskDtl",
                columns: new[] { "PositionGuid", "LegacyId" },
                unique: true,
                filter: "[LegacyId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_RiskDtl_PositionGuid_Probability_Fkey",
                table: "RiskDtl",
                columns: new[] { "PositionGuid", "Probability_Fkey" });

            migrationBuilder.CreateIndex(
                name: "IX_RiskDtl_PositionGuid_RiskHdr_Fkey",
                table: "RiskDtl",
                columns: new[] { "PositionGuid", "RiskHdr_Fkey" });

            migrationBuilder.CreateIndex(
                name: "IX_RiskDtl_PositionGuid_RiskType_Fkey",
                table: "RiskDtl",
                columns: new[] { "PositionGuid", "RiskType_Fkey" });

            migrationBuilder.CreateIndex(
                name: "IX_RiskForms_Guid",
                table: "RiskForms",
                column: "Guid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RiskForms_PositionGuid_LegacyId",
                table: "RiskForms",
                columns: new[] { "PositionGuid", "LegacyId" },
                unique: true,
                filter: "[LegacyId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_RiskHdr_Guid",
                table: "RiskHdr",
                column: "Guid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RiskHdr_PositionGuid_FlwProcessBox_Fkey",
                table: "RiskHdr",
                columns: new[] { "PositionGuid", "FlwProcessBox_Fkey" });

            migrationBuilder.CreateIndex(
                name: "IX_RiskHdr_PositionGuid_LegacyId",
                table: "RiskHdr",
                columns: new[] { "PositionGuid", "LegacyId" },
                unique: true,
                filter: "[LegacyId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_RiskHdr_PositionGuid_ProcessDorehHdr_Fkey",
                table: "RiskHdr",
                columns: new[] { "PositionGuid", "ProcessDorehHdr_Fkey" });

            migrationBuilder.CreateIndex(
                name: "IX_RiskHdr_PositionGuid_RiskForms_Fkey",
                table: "RiskHdr",
                columns: new[] { "PositionGuid", "RiskForms_Fkey" });

            migrationBuilder.CreateIndex(
                name: "IX_RiskMain_Guid",
                table: "RiskMain",
                column: "Guid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RiskMain_PositionGuid_LegacyId",
                table: "RiskMain",
                columns: new[] { "PositionGuid", "LegacyId" },
                unique: true,
                filter: "[LegacyId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_RiskMain_PositionGuid_RiskForms_Fkey",
                table: "RiskMain",
                columns: new[] { "PositionGuid", "RiskForms_Fkey" });

            migrationBuilder.CreateIndex(
                name: "IX_RiskMain_PositionGuid_RiskType_Fkey",
                table: "RiskMain",
                columns: new[] { "PositionGuid", "RiskType_Fkey" });

            migrationBuilder.CreateIndex(
                name: "IX_RiskMain_PositionGuid_RiskTypeInside_Fkey",
                table: "RiskMain",
                columns: new[] { "PositionGuid", "RiskTypeInside_Fkey" });

            migrationBuilder.CreateIndex(
                name: "IX_RiskTypeInside_Guid",
                table: "RiskTypeInside",
                column: "Guid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RiskTypeInside_PositionGuid_LegacyId",
                table: "RiskTypeInside",
                columns: new[] { "PositionGuid", "LegacyId" },
                unique: true,
                filter: "[LegacyId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_StraImpactItem_Guid",
                table: "StraImpactItem",
                column: "Guid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_StraImpactItem_PositionGuid_LegacyId",
                table: "StraImpactItem",
                columns: new[] { "PositionGuid", "LegacyId" },
                unique: true,
                filter: "[LegacyId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Strategies_Guid",
                table: "Strategies",
                column: "Guid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Strategies_PositionGuid_LegacyId",
                table: "Strategies",
                columns: new[] { "PositionGuid", "LegacyId" },
                unique: true,
                filter: "[LegacyId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Tbl_Probability_Guid",
                table: "Tbl_Probability",
                column: "Guid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Tbl_Probability_PositionGuid_LegacyId",
                table: "Tbl_Probability",
                columns: new[] { "PositionGuid", "LegacyId" },
                unique: true,
                filter: "[LegacyId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Tbl_Probability_PositionGuid_VentureColumnNameId",
                table: "Tbl_Probability",
                columns: new[] { "PositionGuid", "VentureColumnNameId" });

            migrationBuilder.CreateIndex(
                name: "IX_TblConvertRisk_Guid",
                table: "TblConvertRisk",
                column: "Guid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TblConvertRisk_PositionGuid_LegacyId",
                table: "TblConvertRisk",
                columns: new[] { "PositionGuid", "LegacyId" },
                unique: true,
                filter: "[LegacyId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_TblConvertRisk_PositionGuid_RiskHdr_Fkey",
                table: "TblConvertRisk",
                columns: new[] { "PositionGuid", "RiskHdr_Fkey" });

            migrationBuilder.CreateIndex(
                name: "IX_TblForms_Guid",
                table: "TblForms",
                column: "Guid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TblForms_PositionGuid_LegacyId",
                table: "TblForms",
                columns: new[] { "PositionGuid", "LegacyId" },
                unique: true,
                filter: "[LegacyId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Venture_Guid",
                table: "Venture",
                column: "Guid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Venture_PositionGuid_FlwProcessBox_Fkey",
                table: "Venture",
                columns: new[] { "PositionGuid", "FlwProcessBox_Fkey" });

            migrationBuilder.CreateIndex(
                name: "IX_Venture_PositionGuid_Impact_Fkey",
                table: "Venture",
                columns: new[] { "PositionGuid", "Impact_Fkey" });

            migrationBuilder.CreateIndex(
                name: "IX_Venture_PositionGuid_LegacyId",
                table: "Venture",
                columns: new[] { "PositionGuid", "LegacyId" },
                unique: true,
                filter: "[LegacyId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Venture_PositionGuid_Period_Fkey",
                table: "Venture",
                columns: new[] { "PositionGuid", "Period_Fkey" });

            migrationBuilder.CreateIndex(
                name: "IX_Venture_PositionGuid_ProcessDorehHdr_Fkey",
                table: "Venture",
                columns: new[] { "PositionGuid", "ProcessDorehHdr_Fkey" });

            migrationBuilder.CreateIndex(
                name: "IX_Venture_PositionGuid_RiskTypeInside_Fkey",
                table: "Venture",
                columns: new[] { "PositionGuid", "RiskTypeInside_Fkey" });

            migrationBuilder.CreateIndex(
                name: "IX_Venture_PositionGuid_VentureResponse_Fkey",
                table: "Venture",
                columns: new[] { "PositionGuid", "VentureResponse_Fkey" });

            migrationBuilder.CreateIndex(
                name: "IX_VentureAgent_Guid",
                table: "VentureAgent",
                column: "Guid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_VentureAgent_PositionGuid_AgentRiskTypeInsideId",
                table: "VentureAgent",
                columns: new[] { "PositionGuid", "AgentRiskTypeInsideId" });

            migrationBuilder.CreateIndex(
                name: "IX_VentureAgent_PositionGuid_LegacyId",
                table: "VentureAgent",
                columns: new[] { "PositionGuid", "LegacyId" },
                unique: true,
                filter: "[LegacyId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_VentureAgent_PositionGuid_Venture_Fkey",
                table: "VentureAgent",
                columns: new[] { "PositionGuid", "Venture_Fkey" });

            migrationBuilder.CreateIndex(
                name: "IX_VentureAnalize_Guid",
                table: "VentureAnalize",
                column: "Guid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_VentureAnalize_PositionGuid_AffectDomainId",
                table: "VentureAnalize",
                columns: new[] { "PositionGuid", "AffectDomainId" });

            migrationBuilder.CreateIndex(
                name: "IX_VentureAnalize_PositionGuid_Compatibility_Fkey",
                table: "VentureAnalize",
                columns: new[] { "PositionGuid", "Compatibility_Fkey" });

            migrationBuilder.CreateIndex(
                name: "IX_VentureAnalize_PositionGuid_Complexity_Fkey",
                table: "VentureAnalize",
                columns: new[] { "PositionGuid", "Complexity_Fkey" });

            migrationBuilder.CreateIndex(
                name: "IX_VentureAnalize_PositionGuid_DominoAffectId",
                table: "VentureAnalize",
                columns: new[] { "PositionGuid", "DominoAffectId" });

            migrationBuilder.CreateIndex(
                name: "IX_VentureAnalize_PositionGuid_Durance_Fkey",
                table: "VentureAnalize",
                columns: new[] { "PositionGuid", "Durance_Fkey" });

            migrationBuilder.CreateIndex(
                name: "IX_VentureAnalize_PositionGuid_FlwProcessBox_Fkey",
                table: "VentureAnalize",
                columns: new[] { "PositionGuid", "FlwProcessBox_Fkey" });

            migrationBuilder.CreateIndex(
                name: "IX_VentureAnalize_PositionGuid_Imediacy_Fkey",
                table: "VentureAnalize",
                columns: new[] { "PositionGuid", "Imediacy_Fkey" });

            migrationBuilder.CreateIndex(
                name: "IX_VentureAnalize_PositionGuid_Impact_Fkey",
                table: "VentureAnalize",
                columns: new[] { "PositionGuid", "Impact_Fkey" });

            migrationBuilder.CreateIndex(
                name: "IX_VentureAnalize_PositionGuid_Intensity_Fkey",
                table: "VentureAnalize",
                columns: new[] { "PositionGuid", "Intensity_Fkey" });

            migrationBuilder.CreateIndex(
                name: "IX_VentureAnalize_PositionGuid_LegacyId",
                table: "VentureAnalize",
                columns: new[] { "PositionGuid", "LegacyId" },
                unique: true,
                filter: "[LegacyId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_VentureAnalize_PositionGuid_ProcessDorehHdr_Fkey",
                table: "VentureAnalize",
                columns: new[] { "PositionGuid", "ProcessDorehHdr_Fkey" });

            migrationBuilder.CreateIndex(
                name: "IX_VentureAnalize_PositionGuid_TblProbability_Fkey",
                table: "VentureAnalize",
                columns: new[] { "PositionGuid", "TblProbability_Fkey" });

            migrationBuilder.CreateIndex(
                name: "IX_VentureAnalize_PositionGuid_Venture_Fkey",
                table: "VentureAnalize",
                columns: new[] { "PositionGuid", "Venture_Fkey" });

            migrationBuilder.CreateIndex(
                name: "IX_VentureAnalize_PositionGuid_VenturePeriod_Fkey",
                table: "VentureAnalize",
                columns: new[] { "PositionGuid", "VenturePeriod_Fkey" });

            migrationBuilder.CreateIndex(
                name: "IX_VentureColumnName_Guid",
                table: "VentureColumnName",
                column: "Guid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_VentureColumnName_PositionGuid_LegacyId",
                table: "VentureColumnName",
                columns: new[] { "PositionGuid", "LegacyId" },
                unique: true,
                filter: "[LegacyId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_VentureColumnName_PositionGuid_TblFormsId",
                table: "VentureColumnName",
                columns: new[] { "PositionGuid", "TblFormsId" });

            migrationBuilder.CreateIndex(
                name: "IX_VentureControli_Guid",
                table: "VentureControli",
                column: "Guid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_VentureControli_PositionGuid_LegacyId",
                table: "VentureControli",
                columns: new[] { "PositionGuid", "LegacyId" },
                unique: true,
                filter: "[LegacyId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_VentureControli_PositionGuid_TblFormsId",
                table: "VentureControli",
                columns: new[] { "PositionGuid", "TblFormsId" });

            migrationBuilder.CreateIndex(
                name: "IX_VentureControli_PositionGuid_Venture_Fkey",
                table: "VentureControli",
                columns: new[] { "PositionGuid", "Venture_Fkey" });

            migrationBuilder.CreateIndex(
                name: "IX_VentureControli_PositionGuid_VentureControliState_Fkey",
                table: "VentureControli",
                columns: new[] { "PositionGuid", "VentureControliState_Fkey" });

            migrationBuilder.CreateIndex(
                name: "IX_VentureControli_PositionGuid_VentureControliType_Fkey",
                table: "VentureControli",
                columns: new[] { "PositionGuid", "VentureControliType_Fkey" });

            migrationBuilder.CreateIndex(
                name: "IX_VentureControliState_Guid",
                table: "VentureControliState",
                column: "Guid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_VentureControliState_PositionGuid_LegacyId",
                table: "VentureControliState",
                columns: new[] { "PositionGuid", "LegacyId" },
                unique: true,
                filter: "[LegacyId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_VentureControliType_Guid",
                table: "VentureControliType",
                column: "Guid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_VentureControliType_PositionGuid_LegacyId",
                table: "VentureControliType",
                columns: new[] { "PositionGuid", "LegacyId" },
                unique: true,
                filter: "[LegacyId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_VentureMerge_Guid",
                table: "VentureMerge",
                column: "Guid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_VentureMerge_PositionGuid_lastFlwProcBox_Fkey",
                table: "VentureMerge",
                columns: new[] { "PositionGuid", "lastFlwProcBox_Fkey" });

            migrationBuilder.CreateIndex(
                name: "IX_VentureMerge_PositionGuid_LegacyId",
                table: "VentureMerge",
                columns: new[] { "PositionGuid", "LegacyId" },
                unique: true,
                filter: "[LegacyId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_VentureMerge_PositionGuid_Venture_Fkey",
                table: "VentureMerge",
                columns: new[] { "PositionGuid", "Venture_Fkey" });

            migrationBuilder.CreateIndex(
                name: "IX_VentureMerge_PositionGuid_VentureMerge_Fkey",
                table: "VentureMerge",
                columns: new[] { "PositionGuid", "VentureMerge_Fkey" });

            migrationBuilder.CreateIndex(
                name: "IX_VenturePeriod_Guid",
                table: "VenturePeriod",
                column: "Guid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_VenturePeriod_PositionGuid_LegacyId",
                table: "VenturePeriod",
                columns: new[] { "PositionGuid", "LegacyId" },
                unique: true,
                filter: "[LegacyId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_VenturePositive_Guid",
                table: "VenturePositive",
                column: "Guid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_VenturePositive_PositionGuid_LegacyId",
                table: "VenturePositive",
                columns: new[] { "PositionGuid", "LegacyId" },
                unique: true,
                filter: "[LegacyId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_VenturePositive_PositionGuid_PositiveRiskTypeInsideId",
                table: "VenturePositive",
                columns: new[] { "PositionGuid", "PositiveRiskTypeInsideId" });

            migrationBuilder.CreateIndex(
                name: "IX_VenturePositive_PositionGuid_Venture_Fkey",
                table: "VenturePositive",
                columns: new[] { "PositionGuid", "Venture_Fkey" });

            migrationBuilder.CreateIndex(
                name: "IX_VentureRelation_Guid",
                table: "VentureRelation",
                column: "Guid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_VentureRelation_PositionGuid_LegacyId",
                table: "VentureRelation",
                columns: new[] { "PositionGuid", "LegacyId" },
                unique: true,
                filter: "[LegacyId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_VentureResponse_Guid",
                table: "VentureResponse",
                column: "Guid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_VentureResponse_PositionGuid_LegacyId",
                table: "VentureResponse",
                columns: new[] { "PositionGuid", "LegacyId" },
                unique: true,
                filter: "[LegacyId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_VentureStrategyImpact_Guid",
                table: "VentureStrategyImpact",
                column: "Guid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_VentureStrategyImpact_PositionGuid_ImpactItemId",
                table: "VentureStrategyImpact",
                columns: new[] { "PositionGuid", "ImpactItemId" });

            migrationBuilder.CreateIndex(
                name: "IX_VentureStrategyImpact_PositionGuid_LegacyId",
                table: "VentureStrategyImpact",
                columns: new[] { "PositionGuid", "LegacyId" },
                unique: true,
                filter: "[LegacyId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_VentureStrategyImpact_PositionGuid_StrategyId",
                table: "VentureStrategyImpact",
                columns: new[] { "PositionGuid", "StrategyId" });

            migrationBuilder.CreateIndex(
                name: "IX_VentureStrategyImpact_PositionGuid_VentureId",
                table: "VentureStrategyImpact",
                columns: new[] { "PositionGuid", "VentureId" });

            migrationBuilder.CreateIndex(
                name: "IX_WorkFlow_Guid",
                table: "WorkFlow",
                column: "Guid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_WorkFlow_PositionGuid_FlwProcessBox_Fkey",
                table: "WorkFlow",
                columns: new[] { "PositionGuid", "FlwProcessBox_Fkey" });

            migrationBuilder.CreateIndex(
                name: "IX_WorkFlow_PositionGuid_LegacyId",
                table: "WorkFlow",
                columns: new[] { "PositionGuid", "LegacyId" },
                unique: true,
                filter: "[LegacyId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_WorkFlow_PositionGuid_TblForms_Fkey",
                table: "WorkFlow",
                columns: new[] { "PositionGuid", "TblForms_Fkey" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AccessRiskForms");

            migrationBuilder.DropTable(
                name: "BookInfoText");

            migrationBuilder.DropTable(
                name: "Config");

            migrationBuilder.DropTable(
                name: "ConfigDisplay");

            migrationBuilder.DropTable(
                name: "ControlDtl");

            migrationBuilder.DropTable(
                name: "DocParagraph");

            migrationBuilder.DropTable(
                name: "DtlStructure");

            migrationBuilder.DropTable(
                name: "EnvEffects");

            migrationBuilder.DropTable(
                name: "EnvEffectsList");

            migrationBuilder.DropTable(
                name: "EnvFeature");

            migrationBuilder.DropTable(
                name: "EnvFeatureDefault");

            migrationBuilder.DropTable(
                name: "EnvTemplateFeature");

            migrationBuilder.DropTable(
                name: "ExcelDomino",
                schema: "archive");

            migrationBuilder.DropTable(
                name: "GradeRisk");

            migrationBuilder.DropTable(
                name: "IdentityComControl");

            migrationBuilder.DropTable(
                name: "IdentityComManage");

            migrationBuilder.DropTable(
                name: "JobHazardsAgent");

            migrationBuilder.DropTable(
                name: "JobHazardsAnalize");

            migrationBuilder.DropTable(
                name: "JY$",
                schema: "archive");

            migrationBuilder.DropTable(
                name: "PersConvert",
                schema: "archive");

            migrationBuilder.DropTable(
                name: "PersonelJob",
                schema: "archive");

            migrationBuilder.DropTable(
                name: "ProcessDorehDtl");

            migrationBuilder.DropTable(
                name: "QFeatureEffects");

            migrationBuilder.DropTable(
                name: "RelationOfficeVenture");

            migrationBuilder.DropTable(
                name: "RiskActions");

            migrationBuilder.DropTable(
                name: "RiskAnalizeLog");

            migrationBuilder.DropTable(
                name: "RiskControl");

            migrationBuilder.DropTable(
                name: "Signature",
                schema: "archive");

            migrationBuilder.DropTable(
                name: "SYSTEM20",
                schema: "archive");

            migrationBuilder.DropTable(
                name: "SYSTEM21",
                schema: "archive");

            migrationBuilder.DropTable(
                name: "System25",
                schema: "archive");

            migrationBuilder.DropTable(
                name: "SYSTEM4",
                schema: "archive");

            migrationBuilder.DropTable(
                name: "SYSTEMReport",
                schema: "archive");

            migrationBuilder.DropTable(
                name: "Tbl_Company",
                schema: "archive");

            migrationBuilder.DropTable(
                name: "Tbl_Office",
                schema: "archive");

            migrationBuilder.DropTable(
                name: "Tbl_Personel",
                schema: "archive");

            migrationBuilder.DropTable(
                name: "TblConvertRisk");

            migrationBuilder.DropTable(
                name: "TblDelegatePerson",
                schema: "archive");

            migrationBuilder.DropTable(
                name: "TblDelegatePersonLog",
                schema: "archive");

            migrationBuilder.DropTable(
                name: "temp",
                schema: "archive");

            migrationBuilder.DropTable(
                name: "UserGroupType",
                schema: "archive");

            migrationBuilder.DropTable(
                name: "VentureAgent");

            migrationBuilder.DropTable(
                name: "VentureAnalize");

            migrationBuilder.DropTable(
                name: "VentureAnalize_1",
                schema: "archive");

            migrationBuilder.DropTable(
                name: "VentureControli");

            migrationBuilder.DropTable(
                name: "VentureMerge");

            migrationBuilder.DropTable(
                name: "VenturePositive");

            migrationBuilder.DropTable(
                name: "VentureRelation");

            migrationBuilder.DropTable(
                name: "VentureStrategyImpact");

            migrationBuilder.DropTable(
                name: "WorkFlow");

            migrationBuilder.DropTable(
                name: "WorkFlow1",
                schema: "archive");

            migrationBuilder.DropTable(
                name: "WorkFlowCopy",
                schema: "archive");

            migrationBuilder.DropTable(
                name: "BookInfoDtl");

            migrationBuilder.DropTable(
                name: "ControlHdr");

            migrationBuilder.DropTable(
                name: "HdrStructure");

            migrationBuilder.DropTable(
                name: "EnvTemplateActivity");

            migrationBuilder.DropTable(
                name: "ForceRisk");

            migrationBuilder.DropTable(
                name: "IdentityHdr");

            migrationBuilder.DropTable(
                name: "JobHazardsHdr");

            migrationBuilder.DropTable(
                name: "EnvFeatureAndEffectsDtl");

            migrationBuilder.DropTable(
                name: "ParameterFeatureEffects");

            migrationBuilder.DropTable(
                name: "RelationPersVenture");

            migrationBuilder.DropTable(
                name: "RiskAnalize");

            migrationBuilder.DropTable(
                name: "AffectDomain");

            migrationBuilder.DropTable(
                name: "Compatibility");

            migrationBuilder.DropTable(
                name: "Complexity");

            migrationBuilder.DropTable(
                name: "DominoAffect");

            migrationBuilder.DropTable(
                name: "Durance");

            migrationBuilder.DropTable(
                name: "Imediacy");

            migrationBuilder.DropTable(
                name: "Intensity");

            migrationBuilder.DropTable(
                name: "Tbl_Probability");

            migrationBuilder.DropTable(
                name: "VentureControliState");

            migrationBuilder.DropTable(
                name: "VentureControliType");

            migrationBuilder.DropTable(
                name: "StraImpactItem");

            migrationBuilder.DropTable(
                name: "Strategies");

            migrationBuilder.DropTable(
                name: "Venture");

            migrationBuilder.DropTable(
                name: "BookInfoHdr");

            migrationBuilder.DropTable(
                name: "Chemical");

            migrationBuilder.DropTable(
                name: "EnvTemplateOffice");

            migrationBuilder.DropTable(
                name: "Approach");

            migrationBuilder.DropTable(
                name: "RiskDtl");

            migrationBuilder.DropTable(
                name: "HazarsType");

            migrationBuilder.DropTable(
                name: "JobHazardsPeriod");

            migrationBuilder.DropTable(
                name: "EnvActivity");

            migrationBuilder.DropTable(
                name: "EnvFeatureAndEffectsHdr");

            migrationBuilder.DropTable(
                name: "RiskMain");

            migrationBuilder.DropTable(
                name: "VentureColumnName");

            migrationBuilder.DropTable(
                name: "Impact");

            migrationBuilder.DropTable(
                name: "VenturePeriod");

            migrationBuilder.DropTable(
                name: "VentureResponse");

            migrationBuilder.DropTable(
                name: "RiskHdr");

            migrationBuilder.DropTable(
                name: "RiskTypeInside");

            migrationBuilder.DropTable(
                name: "FlwProcessBox");

            migrationBuilder.DropTable(
                name: "ProcessDorehHdr");

            migrationBuilder.DropTable(
                name: "RiskForms");

            migrationBuilder.DropTable(
                name: "TblForms");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_RiskType_PositionGuid_Id",
                table: "RiskType");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_Probability_PositionGuid_Id",
                table: "Probability");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_Consequence_PositionGuid_Id",
                table: "Consequence");

            migrationBuilder.DropColumn(
                name: "LegacyPersonnelId",
                table: "RiskType");
        }
    }
}
