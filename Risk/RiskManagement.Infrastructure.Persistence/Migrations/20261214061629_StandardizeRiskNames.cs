using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RiskManagement.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class StandardizeRiskNames : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AccessRiskForms_RiskForms_PositionGuid_RiskForms_Fkey",
                table: "AccessRiskForms");

            migrationBuilder.DropForeignKey(
                name: "FK_Compatibility_VentureColumnName_PositionGuid_VentureColumnNameId",
                table: "Compatibility");

            migrationBuilder.DropForeignKey(
                name: "FK_ControlDtl_ControlHdr_PositionGuid_ControlHdr_Fkey",
                table: "ControlDtl");

            migrationBuilder.DropForeignKey(
                name: "FK_ControlHdr_FlwProcessBox_PositionGuid_FlwProcessBox_Fkey",
                table: "ControlHdr");

            migrationBuilder.DropForeignKey(
                name: "FK_ControlHdr_ProcessDorehHdr_PositionGuid_ProcessDorehHdr_Fkey",
                table: "ControlHdr");

            migrationBuilder.DropForeignKey(
                name: "FK_ControlHdr_RiskDtl_PositionGuid_RiskDtl_Fkey",
                table: "ControlHdr");

            migrationBuilder.DropForeignKey(
                name: "FK_ControlHdr_RiskHdr_PositionGuid_RiskHdr_Fkey",
                table: "ControlHdr");

            migrationBuilder.DropForeignKey(
                name: "FK_DtlStructure_HdrStructure_PositionGuid_HdrStructure_Fkey",
                table: "DtlStructure");

            migrationBuilder.DropForeignKey(
                name: "FK_EnvEffectsList_EnvFeatureAndEffectsDtl_PositionGuid_EnvFeatureAndEffectsDtl_Fkey",
                table: "EnvEffectsList");

            migrationBuilder.DropForeignKey(
                name: "FK_EnvFeatureAndEffectsDtl_EnvActivity_PositionGuid_EnvActivity_Fkey",
                table: "EnvFeatureAndEffectsDtl");

            migrationBuilder.DropForeignKey(
                name: "FK_EnvFeatureAndEffectsDtl_EnvFeatureAndEffectsHdr_PositionGuid_EnvFeatureAndEffectsHdr_Fkey",
                table: "EnvFeatureAndEffectsDtl");

            migrationBuilder.DropForeignKey(
                name: "FK_EnvTemplateActivity_EnvActivity_PositionGuid_EnvActivity_Fkey",
                table: "EnvTemplateActivity");

            migrationBuilder.DropForeignKey(
                name: "FK_EnvTemplateActivity_EnvTemplateOffice_PositionGuid_EnvTemplateOffice_Fkey",
                table: "EnvTemplateActivity");

            migrationBuilder.DropForeignKey(
                name: "FK_EnvTemplateFeature_EnvTemplateActivity_PositionGuid_EnvTemplateActivity_Fkey",
                table: "EnvTemplateFeature");

            migrationBuilder.DropForeignKey(
                name: "FK_ForceRisk_Approach_PositionGuid_Approach_Fkey",
                table: "ForceRisk");

            migrationBuilder.DropForeignKey(
                name: "FK_GradeRisk_Consequence_PositionGuid_Consequence_Fkey",
                table: "GradeRisk");

            migrationBuilder.DropForeignKey(
                name: "FK_GradeRisk_ForceRisk_PositionGuid_ForceRisk_Fkey",
                table: "GradeRisk");

            migrationBuilder.DropForeignKey(
                name: "FK_GradeRisk_Probability_PositionGuid_Probability_Fkey",
                table: "GradeRisk");

            migrationBuilder.DropForeignKey(
                name: "FK_IdentityComControl_IdentityHdr_PositionGuid_IdentityHdr_Fkey",
                table: "IdentityComControl");

            migrationBuilder.DropForeignKey(
                name: "FK_IdentityComManage_IdentityHdr_PositionGuid_IdentityHdr_Fkey",
                table: "IdentityComManage");

            migrationBuilder.DropForeignKey(
                name: "FK_IdentityHdr_RiskDtl_PositionGuid_RiskDtl_Fkey",
                table: "IdentityHdr");

            migrationBuilder.DropForeignKey(
                name: "FK_IdentityHdr_RiskHdr_PositionGuid_RiskHdr_Fkey",
                table: "IdentityHdr");

            migrationBuilder.DropForeignKey(
                name: "FK_IdentityHdr_RiskTypeInside_PositionGuid_RiskTypeInside_Fkey",
                table: "IdentityHdr");

            migrationBuilder.DropForeignKey(
                name: "FK_Intensity_VentureColumnName_PositionGuid_VentureColumnNameId",
                table: "Intensity");

            migrationBuilder.DropForeignKey(
                name: "FK_JobHazardsAgent_JobHazardsHdr_PositionGuid_JobHazardsHdrId",
                table: "JobHazardsAgent");

            migrationBuilder.DropForeignKey(
                name: "FK_JobHazardsAnalize_Intensity_PositionGuid_IntensityId",
                table: "JobHazardsAnalize");

            migrationBuilder.DropForeignKey(
                name: "FK_JobHazardsAnalize_JobHazardsHdr_PositionGuid_JobHazardsHdrId",
                table: "JobHazardsAnalize");

            migrationBuilder.DropForeignKey(
                name: "FK_JobHazardsAnalize_JobHazardsPeriod_PositionGuid_JobHazardsPeriodId",
                table: "JobHazardsAnalize");

            migrationBuilder.DropForeignKey(
                name: "FK_JobHazardsAnalize_Tbl_Probability_PositionGuid_TblProbabilityId",
                table: "JobHazardsAnalize");

            migrationBuilder.DropForeignKey(
                name: "FK_JobHazardsHdr_FlwProcessBox_PositionGuid_FlwProcBoxId",
                table: "JobHazardsHdr");

            migrationBuilder.DropForeignKey(
                name: "FK_JobHazardsHdr_HazarsType_PositionGuid_HazarsTypeId",
                table: "JobHazardsHdr");

            migrationBuilder.DropForeignKey(
                name: "FK_JobHazardsHdr_JobHazardsPeriod_PositionGuid_JobHazardsPeriodId",
                table: "JobHazardsHdr");

            migrationBuilder.DropForeignKey(
                name: "FK_JobHazardsHdr_ProcessDorehHdr_PositionGuid_ProcessDorehHdrId",
                table: "JobHazardsHdr");

            migrationBuilder.DropForeignKey(
                name: "FK_ProcessDorehHdr_TblForms_PositionGuid_TblForms_Fkey",
                table: "ProcessDorehHdr");

            migrationBuilder.DropForeignKey(
                name: "FK_QFeatureEffects_EnvFeatureAndEffectsDtl_PositionGuid_EnvFeatureAndEffectsDtlId",
                table: "QFeatureEffects");

            migrationBuilder.DropForeignKey(
                name: "FK_QFeatureEffects_ParameterFeatureEffects_PositionGuid_ParameterFeatureEffectsId",
                table: "QFeatureEffects");

            migrationBuilder.DropForeignKey(
                name: "FK_RelationOfficeVenture_RelationPersVenture_PositionGuid_RelationPersVenture_Fkey",
                table: "RelationOfficeVenture");

            migrationBuilder.DropForeignKey(
                name: "FK_RiskActions_RiskDtl_PositionGuid_RiskDtl_Fkey",
                table: "RiskActions");

            migrationBuilder.DropForeignKey(
                name: "FK_RiskAnalize_Consequence_PositionGuid_Consequence_Fkey",
                table: "RiskAnalize");

            migrationBuilder.DropForeignKey(
                name: "FK_RiskAnalize_FlwProcessBox_PositionGuid_FlwProcessBox_Fkey",
                table: "RiskAnalize");

            migrationBuilder.DropForeignKey(
                name: "FK_RiskAnalize_Probability_PositionGuid_Probability_Fkey",
                table: "RiskAnalize");

            migrationBuilder.DropForeignKey(
                name: "FK_RiskAnalize_ProcessDorehHdr_PositionGuid_ProcessDorehHdr_Fkey",
                table: "RiskAnalize");

            migrationBuilder.DropForeignKey(
                name: "FK_RiskAnalize_RiskMain_PositionGuid_RiskMain_Fkey",
                table: "RiskAnalize");

            migrationBuilder.DropForeignKey(
                name: "FK_RiskAnalizeLog_Consequence_PositionGuid_Consequence_AfterFkey",
                table: "RiskAnalizeLog");

            migrationBuilder.DropForeignKey(
                name: "FK_RiskAnalizeLog_Consequence_PositionGuid_Consequence_BeforeFkey",
                table: "RiskAnalizeLog");

            migrationBuilder.DropForeignKey(
                name: "FK_RiskAnalizeLog_FlwProcessBox_PositionGuid_FlwProcessBox_Fkey",
                table: "RiskAnalizeLog");

            migrationBuilder.DropForeignKey(
                name: "FK_RiskAnalizeLog_Probability_PositionGuid_Probability_BeforeFkey",
                table: "RiskAnalizeLog");

            migrationBuilder.DropForeignKey(
                name: "FK_RiskAnalizeLog_ProcessDorehHdr_PositionGuid_ProcessDorehHdr_Fkey",
                table: "RiskAnalizeLog");

            migrationBuilder.DropForeignKey(
                name: "FK_RiskAnalizeLog_RiskAnalize_PositionGuid_RiskAnalize_Fkey",
                table: "RiskAnalizeLog");

            migrationBuilder.DropForeignKey(
                name: "FK_RiskAnalizeLog_RiskMain_PositionGuid_RiskMain_Fkey",
                table: "RiskAnalizeLog");

            migrationBuilder.DropForeignKey(
                name: "FK_RiskControl_RiskAnalize_PositionGuid_RiskAnalize_Fkey",
                table: "RiskControl");

            migrationBuilder.DropForeignKey(
                name: "FK_RiskControl_RiskMain_PositionGuid_RiskMain_Fkey",
                table: "RiskControl");

            migrationBuilder.DropForeignKey(
                name: "FK_RiskDtl_Consequence_PositionGuid_Consequence_Fkey",
                table: "RiskDtl");

            migrationBuilder.DropForeignKey(
                name: "FK_RiskDtl_Probability_PositionGuid_Probability_Fkey",
                table: "RiskDtl");

            migrationBuilder.DropForeignKey(
                name: "FK_RiskDtl_RiskHdr_PositionGuid_RiskHdr_Fkey",
                table: "RiskDtl");

            migrationBuilder.DropForeignKey(
                name: "FK_RiskDtl_RiskType_PositionGuid_RiskType_Fkey",
                table: "RiskDtl");

            migrationBuilder.DropForeignKey(
                name: "FK_RiskHdr_FlwProcessBox_PositionGuid_FlwProcessBox_Fkey",
                table: "RiskHdr");

            migrationBuilder.DropForeignKey(
                name: "FK_RiskHdr_ProcessDorehHdr_PositionGuid_ProcessDorehHdr_Fkey",
                table: "RiskHdr");

            migrationBuilder.DropForeignKey(
                name: "FK_RiskHdr_RiskForms_PositionGuid_RiskForms_Fkey",
                table: "RiskHdr");

            migrationBuilder.DropForeignKey(
                name: "FK_RiskMain_RiskForms_PositionGuid_RiskForms_Fkey",
                table: "RiskMain");

            migrationBuilder.DropForeignKey(
                name: "FK_RiskMain_RiskTypeInside_PositionGuid_RiskTypeInside_Fkey",
                table: "RiskMain");

            migrationBuilder.DropForeignKey(
                name: "FK_RiskMain_RiskType_PositionGuid_RiskType_Fkey",
                table: "RiskMain");

            migrationBuilder.DropForeignKey(
                name: "FK_Tbl_Probability_VentureColumnName_PositionGuid_VentureColumnNameId",
                table: "Tbl_Probability");

            migrationBuilder.DropForeignKey(
                name: "FK_TblConvertRisk_RiskHdr_PositionGuid_RiskHdr_Fkey",
                table: "TblConvertRisk");

            migrationBuilder.DropForeignKey(
                name: "FK_Venture_FlwProcessBox_PositionGuid_FlwProcessBox_Fkey",
                table: "Venture");

            migrationBuilder.DropForeignKey(
                name: "FK_Venture_Impact_PositionGuid_Impact_Fkey",
                table: "Venture");

            migrationBuilder.DropForeignKey(
                name: "FK_Venture_ProcessDorehHdr_PositionGuid_ProcessDorehHdr_Fkey",
                table: "Venture");

            migrationBuilder.DropForeignKey(
                name: "FK_Venture_RiskTypeInside_PositionGuid_RiskTypeInside_Fkey",
                table: "Venture");

            migrationBuilder.DropForeignKey(
                name: "FK_Venture_VenturePeriod_PositionGuid_Period_Fkey",
                table: "Venture");

            migrationBuilder.DropForeignKey(
                name: "FK_Venture_VentureResponse_PositionGuid_VentureResponse_Fkey",
                table: "Venture");

            migrationBuilder.DropForeignKey(
                name: "FK_VentureAgent_RiskTypeInside_PositionGuid_AgentRiskTypeInsideId",
                table: "VentureAgent");

            migrationBuilder.DropForeignKey(
                name: "FK_VentureAgent_Venture_PositionGuid_Venture_Fkey",
                table: "VentureAgent");

            migrationBuilder.DropForeignKey(
                name: "FK_VentureAnalize_AffectDomain_PositionGuid_AffectDomainId",
                table: "VentureAnalize");

            migrationBuilder.DropForeignKey(
                name: "FK_VentureAnalize_Compatibility_PositionGuid_Compatibility_Fkey",
                table: "VentureAnalize");

            migrationBuilder.DropForeignKey(
                name: "FK_VentureAnalize_Complexity_PositionGuid_Complexity_Fkey",
                table: "VentureAnalize");

            migrationBuilder.DropForeignKey(
                name: "FK_VentureAnalize_DominoAffect_PositionGuid_DominoAffectId",
                table: "VentureAnalize");

            migrationBuilder.DropForeignKey(
                name: "FK_VentureAnalize_Durance_PositionGuid_Durance_Fkey",
                table: "VentureAnalize");

            migrationBuilder.DropForeignKey(
                name: "FK_VentureAnalize_FlwProcessBox_PositionGuid_FlwProcessBox_Fkey",
                table: "VentureAnalize");

            migrationBuilder.DropForeignKey(
                name: "FK_VentureAnalize_Imediacy_PositionGuid_Imediacy_Fkey",
                table: "VentureAnalize");

            migrationBuilder.DropForeignKey(
                name: "FK_VentureAnalize_Impact_PositionGuid_Impact_Fkey",
                table: "VentureAnalize");

            migrationBuilder.DropForeignKey(
                name: "FK_VentureAnalize_Intensity_PositionGuid_Intensity_Fkey",
                table: "VentureAnalize");

            migrationBuilder.DropForeignKey(
                name: "FK_VentureAnalize_ProcessDorehHdr_PositionGuid_ProcessDorehHdr_Fkey",
                table: "VentureAnalize");

            migrationBuilder.DropForeignKey(
                name: "FK_VentureAnalize_Tbl_Probability_PositionGuid_TblProbability_Fkey",
                table: "VentureAnalize");

            migrationBuilder.DropForeignKey(
                name: "FK_VentureAnalize_VenturePeriod_PositionGuid_VenturePeriod_Fkey",
                table: "VentureAnalize");

            migrationBuilder.DropForeignKey(
                name: "FK_VentureAnalize_Venture_PositionGuid_Venture_Fkey",
                table: "VentureAnalize");

            migrationBuilder.DropForeignKey(
                name: "FK_VentureColumnName_TblForms_PositionGuid_TblFormsId",
                table: "VentureColumnName");

            migrationBuilder.DropForeignKey(
                name: "FK_VentureControli_TblForms_PositionGuid_TblFormsId",
                table: "VentureControli");

            migrationBuilder.DropForeignKey(
                name: "FK_VentureControli_VentureControliState_PositionGuid_VentureControliState_Fkey",
                table: "VentureControli");

            migrationBuilder.DropForeignKey(
                name: "FK_VentureControli_VentureControliType_PositionGuid_VentureControliType_Fkey",
                table: "VentureControli");

            migrationBuilder.DropForeignKey(
                name: "FK_VentureControli_Venture_PositionGuid_Venture_Fkey",
                table: "VentureControli");

            migrationBuilder.DropForeignKey(
                name: "FK_VentureMerge_FlwProcessBox_PositionGuid_lastFlwProcBox_Fkey",
                table: "VentureMerge");

            migrationBuilder.DropForeignKey(
                name: "FK_VentureMerge_Venture_PositionGuid_VentureMerge_Fkey",
                table: "VentureMerge");

            migrationBuilder.DropForeignKey(
                name: "FK_VentureMerge_Venture_PositionGuid_Venture_Fkey",
                table: "VentureMerge");

            migrationBuilder.DropForeignKey(
                name: "FK_VenturePositive_RiskTypeInside_PositionGuid_PositiveRiskTypeInsideId",
                table: "VenturePositive");

            migrationBuilder.DropForeignKey(
                name: "FK_VenturePositive_Venture_PositionGuid_Venture_Fkey",
                table: "VenturePositive");

            migrationBuilder.DropForeignKey(
                name: "FK_VentureStrategyImpact_StraImpactItem_PositionGuid_ImpactItemId",
                table: "VentureStrategyImpact");

            migrationBuilder.DropForeignKey(
                name: "FK_VentureStrategyImpact_Strategies_PositionGuid_StrategyId",
                table: "VentureStrategyImpact");

            migrationBuilder.DropForeignKey(
                name: "FK_VentureStrategyImpact_Venture_PositionGuid_VentureId",
                table: "VentureStrategyImpact");

            migrationBuilder.DropForeignKey(
                name: "FK_WorkFlow_FlwProcessBox_PositionGuid_FlwProcessBox_Fkey",
                table: "WorkFlow");

            migrationBuilder.DropForeignKey(
                name: "FK_WorkFlow_TblForms_PositionGuid_TblForms_Fkey",
                table: "WorkFlow");

            migrationBuilder.DropPrimaryKey(
                name: "PK_WorkFlow",
                table: "WorkFlow");

            migrationBuilder.DropPrimaryKey(
                name: "PK_VentureStrategyImpact",
                table: "VentureStrategyImpact");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_VentureResponse_PositionGuid_VentureResponse_Pkey",
                table: "VentureResponse");

            migrationBuilder.DropPrimaryKey(
                name: "PK_VentureResponse",
                table: "VentureResponse");

            migrationBuilder.DropPrimaryKey(
                name: "PK_VentureRelation",
                table: "VentureRelation");

            migrationBuilder.DropPrimaryKey(
                name: "PK_VenturePositive",
                table: "VenturePositive");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_VenturePeriod_PositionGuid_VenturePeriod_Pkey",
                table: "VenturePeriod");

            migrationBuilder.DropPrimaryKey(
                name: "PK_VenturePeriod",
                table: "VenturePeriod");

            migrationBuilder.DropPrimaryKey(
                name: "PK_VentureMerge",
                table: "VentureMerge");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_VentureControliType_PositionGuid_VentureControliType_Pkey",
                table: "VentureControliType");

            migrationBuilder.DropPrimaryKey(
                name: "PK_VentureControliType",
                table: "VentureControliType");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_VentureControliState_PositionGuid_VentureControliState_Pkey",
                table: "VentureControliState");

            migrationBuilder.DropPrimaryKey(
                name: "PK_VentureControliState",
                table: "VentureControliState");

            migrationBuilder.DropPrimaryKey(
                name: "PK_VentureControli",
                table: "VentureControli");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_VentureColumnName_PositionGuid_Id",
                table: "VentureColumnName");

            migrationBuilder.DropPrimaryKey(
                name: "PK_VentureColumnName",
                table: "VentureColumnName");

            migrationBuilder.DropPrimaryKey(
                name: "PK_VentureAnalize",
                table: "VentureAnalize");

            migrationBuilder.DropPrimaryKey(
                name: "PK_VentureAgent",
                table: "VentureAgent");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_Venture_PositionGuid_Venture_Pkey",
                table: "Venture");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Venture",
                table: "Venture");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_TblForms_PositionGuid_TblForms_Pkey",
                table: "TblForms");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TblForms",
                table: "TblForms");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TblConvertRisk",
                table: "TblConvertRisk");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_Tbl_Probability_PositionGuid_Probability_Pkey",
                table: "Tbl_Probability");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Tbl_Probability",
                table: "Tbl_Probability");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_Strategies_PositionGuid_Id",
                table: "Strategies");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Strategies",
                table: "Strategies");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_StraImpactItem_PositionGuid_Id",
                table: "StraImpactItem");

            migrationBuilder.DropPrimaryKey(
                name: "PK_StraImpactItem",
                table: "StraImpactItem");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_RiskTypeInside_PositionGuid_RiskTypeInside_Pkey",
                table: "RiskTypeInside");

            migrationBuilder.DropPrimaryKey(
                name: "PK_RiskTypeInside",
                table: "RiskTypeInside");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_RiskType_PositionGuid_Id",
                table: "RiskType");

            migrationBuilder.DropPrimaryKey(
                name: "PK_RiskType",
                table: "RiskType");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_RiskMain_PositionGuid_RiskMain_Pkey",
                table: "RiskMain");

            migrationBuilder.DropPrimaryKey(
                name: "PK_RiskMain",
                table: "RiskMain");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_RiskHdr_PositionGuid_RiskHdr_Pkey",
                table: "RiskHdr");

            migrationBuilder.DropPrimaryKey(
                name: "PK_RiskHdr",
                table: "RiskHdr");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_RiskForms_PositionGuid_RiskForms_Pkey",
                table: "RiskForms");

            migrationBuilder.DropPrimaryKey(
                name: "PK_RiskForms",
                table: "RiskForms");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_RiskDtl_PositionGuid_RiskDtl_Pkey",
                table: "RiskDtl");

            migrationBuilder.DropPrimaryKey(
                name: "PK_RiskDtl",
                table: "RiskDtl");

            migrationBuilder.DropPrimaryKey(
                name: "PK_RiskControl",
                table: "RiskControl");

            migrationBuilder.DropPrimaryKey(
                name: "PK_RiskAnalizeLog",
                table: "RiskAnalizeLog");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_RiskAnalize_PositionGuid_RiskAnalize_Pkey",
                table: "RiskAnalize");

            migrationBuilder.DropPrimaryKey(
                name: "PK_RiskAnalize",
                table: "RiskAnalize");

            migrationBuilder.DropPrimaryKey(
                name: "PK_RiskActions",
                table: "RiskActions");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_RelationPersVenture_PositionGuid_RelationPersVenture_Pkey",
                table: "RelationPersVenture");

            migrationBuilder.DropPrimaryKey(
                name: "PK_RelationPersVenture",
                table: "RelationPersVenture");

            migrationBuilder.DropPrimaryKey(
                name: "PK_RelationOfficeVenture",
                table: "RelationOfficeVenture");

            migrationBuilder.DropPrimaryKey(
                name: "PK_QFeatureEffects",
                table: "QFeatureEffects");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_ProcessDorehHdr_PositionGuid_ProcessDorehHdr_Pkey",
                table: "ProcessDorehHdr");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ProcessDorehHdr",
                table: "ProcessDorehHdr");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_Probability_PositionGuid_Id",
                table: "Probability");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Probability",
                table: "Probability");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_ParameterFeatureEffects_PositionGuid_Id",
                table: "ParameterFeatureEffects");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ParameterFeatureEffects",
                table: "ParameterFeatureEffects");

            migrationBuilder.DropPrimaryKey(
                name: "PK_OperationLog",
                table: "OperationLog");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_JobHazardsPeriod_PositionGuid_Id",
                table: "JobHazardsPeriod");

            migrationBuilder.DropPrimaryKey(
                name: "PK_JobHazardsPeriod",
                table: "JobHazardsPeriod");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_JobHazardsHdr_PositionGuid_Id",
                table: "JobHazardsHdr");

            migrationBuilder.DropPrimaryKey(
                name: "PK_JobHazardsHdr",
                table: "JobHazardsHdr");

            migrationBuilder.DropPrimaryKey(
                name: "PK_JobHazardsAnalize",
                table: "JobHazardsAnalize");

            migrationBuilder.DropPrimaryKey(
                name: "PK_JobHazardsAgent",
                table: "JobHazardsAgent");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_Intensity_PositionGuid_Intensity_Pkey",
                table: "Intensity");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Intensity",
                table: "Intensity");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_Impact_PositionGuid_Impact_Pkey",
                table: "Impact");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Impact",
                table: "Impact");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_Imediacy_PositionGuid_Imediacy_Pkey",
                table: "Imediacy");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Imediacy",
                table: "Imediacy");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_IdentityHdr_PositionGuid_IdentityHdr_Pkey",
                table: "IdentityHdr");

            migrationBuilder.DropPrimaryKey(
                name: "PK_IdentityHdr",
                table: "IdentityHdr");

            migrationBuilder.DropPrimaryKey(
                name: "PK_IdentityComManage",
                table: "IdentityComManage");

            migrationBuilder.DropPrimaryKey(
                name: "PK_IdentityComControl",
                table: "IdentityComControl");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_HdrStructure_PositionGuid_HdrStructure_Pkey",
                table: "HdrStructure");

            migrationBuilder.DropPrimaryKey(
                name: "PK_HdrStructure",
                table: "HdrStructure");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_HazarsType_PositionGuid_Id",
                table: "HazarsType");

            migrationBuilder.DropPrimaryKey(
                name: "PK_HazarsType",
                table: "HazarsType");

            migrationBuilder.DropPrimaryKey(
                name: "PK_GradeRisk",
                table: "GradeRisk");

            migrationBuilder.DropIndex(
                name: "IX_GradeRisk_PositionGuid_Probability_Fkey_Consequence_Fkey",
                table: "GradeRisk");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_ForceRisk_PositionGuid_ForceRisk_Pkey",
                table: "ForceRisk");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ForceRisk",
                table: "ForceRisk");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_FlwProcessBox_PositionGuid_FlwProcessBox_Pkey",
                table: "FlwProcessBox");

            migrationBuilder.DropPrimaryKey(
                name: "PK_FlwProcessBox",
                table: "FlwProcessBox");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_EnvTemplateOffice_PositionGuid_EnvTemplateOffice_Pkey",
                table: "EnvTemplateOffice");

            migrationBuilder.DropPrimaryKey(
                name: "PK_EnvTemplateOffice",
                table: "EnvTemplateOffice");

            migrationBuilder.DropPrimaryKey(
                name: "PK_EnvTemplateFeature",
                table: "EnvTemplateFeature");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_EnvTemplateActivity_PositionGuid_EnvTemplateActivity_Pkey",
                table: "EnvTemplateActivity");

            migrationBuilder.DropPrimaryKey(
                name: "PK_EnvTemplateActivity",
                table: "EnvTemplateActivity");

            migrationBuilder.DropPrimaryKey(
                name: "PK_EnvFeatureDefault",
                table: "EnvFeatureDefault");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_EnvFeatureAndEffectsHdr_PositionGuid_EnvFeatureAndEffectsHdr_Pkey",
                table: "EnvFeatureAndEffectsHdr");

            migrationBuilder.DropPrimaryKey(
                name: "PK_EnvFeatureAndEffectsHdr",
                table: "EnvFeatureAndEffectsHdr");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_EnvFeatureAndEffectsDtl_PositionGuid_EnvFeatureAndEffectsDtl_Pkey",
                table: "EnvFeatureAndEffectsDtl");

            migrationBuilder.DropPrimaryKey(
                name: "PK_EnvFeatureAndEffectsDtl",
                table: "EnvFeatureAndEffectsDtl");

            migrationBuilder.DropPrimaryKey(
                name: "PK_EnvFeature",
                table: "EnvFeature");

            migrationBuilder.DropPrimaryKey(
                name: "PK_EnvEffectsList",
                table: "EnvEffectsList");

            migrationBuilder.DropPrimaryKey(
                name: "PK_EnvEffects",
                table: "EnvEffects");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_EnvActivity_PositionGuid_EnvActivity_Pkey",
                table: "EnvActivity");

            migrationBuilder.DropPrimaryKey(
                name: "PK_EnvActivity",
                table: "EnvActivity");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_Durance_PositionGuid_Durance_Pkey",
                table: "Durance");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Durance",
                table: "Durance");

            migrationBuilder.DropPrimaryKey(
                name: "PK_DtlStructure",
                table: "DtlStructure");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_DominoAffect_PositionGuid_DominoAffectId",
                table: "DominoAffect");

            migrationBuilder.DropPrimaryKey(
                name: "PK_DominoAffect",
                table: "DominoAffect");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_ControlHdr_PositionGuid_ControlHdr_Pkey",
                table: "ControlHdr");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ControlHdr",
                table: "ControlHdr");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ControlDtl",
                table: "ControlDtl");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_Consequence_PositionGuid_Id",
                table: "Consequence");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Consequence",
                table: "Consequence");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_Complexity_PositionGuid_Complexity_Pkey",
                table: "Complexity");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Complexity",
                table: "Complexity");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_Compatibility_PositionGuid_Compatibility_Pkey",
                table: "Compatibility");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Compatibility",
                table: "Compatibility");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_Approach_PositionGuid_Approach_Pkey",
                table: "Approach");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Approach",
                table: "Approach");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_AffectDomain_PositionGuid_AffectDomainId",
                table: "AffectDomain");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AffectDomain",
                table: "AffectDomain");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AccessRiskForms",
                table: "AccessRiskForms");

            migrationBuilder.DropIndex(
                name: "IX_AccessRiskForms_PositionGuid_RiskForms_Fkey",
                table: "AccessRiskForms");

            migrationBuilder.RenameTable(
                name: "WorkFlow",
                newName: "Workflows");

            migrationBuilder.RenameTable(
                name: "VentureStrategyImpact",
                newName: "VentureStrategyImpacts");

            migrationBuilder.RenameTable(
                name: "VentureResponse",
                newName: "VentureResponses");

            migrationBuilder.RenameTable(
                name: "VentureRelation",
                newName: "VentureRelations");

            migrationBuilder.RenameTable(
                name: "VenturePositive",
                newName: "VenturePositiveFactors");

            migrationBuilder.RenameTable(
                name: "VenturePeriod",
                newName: "VenturePeriods");

            migrationBuilder.RenameTable(
                name: "VentureMerge",
                newName: "VentureMerges");

            migrationBuilder.RenameTable(
                name: "VentureControliType",
                newName: "VentureControlTypes");

            migrationBuilder.RenameTable(
                name: "VentureControliState",
                newName: "VentureControlStatuses");

            migrationBuilder.RenameTable(
                name: "VentureControli",
                newName: "VentureControls");

            migrationBuilder.RenameTable(
                name: "VentureColumnName",
                newName: "VentureColumns");

            migrationBuilder.RenameTable(
                name: "VentureAnalize",
                newName: "VentureAnalyses");

            migrationBuilder.RenameTable(
                name: "VentureAgent",
                newName: "VentureAgents");

            migrationBuilder.RenameTable(
                name: "Venture",
                newName: "Ventures");

            migrationBuilder.RenameTable(
                name: "TblForms",
                newName: "FormDefinitions");

            migrationBuilder.RenameTable(
                name: "TblConvertRisk",
                newName: "RiskConversions");

            migrationBuilder.RenameTable(
                name: "Tbl_Probability",
                newName: "VentureProbabilities");

            migrationBuilder.RenameTable(
                name: "Strategies",
                newName: "RiskStrategies");

            migrationBuilder.RenameTable(
                name: "StraImpactItem",
                newName: "StrategyImpactItems");

            migrationBuilder.RenameTable(
                name: "RiskTypeInside",
                newName: "InternalRiskTypes");

            migrationBuilder.RenameTable(
                name: "RiskType",
                newName: "RiskTypes");

            migrationBuilder.RenameTable(
                name: "RiskMain",
                newName: "RiskRecords");

            migrationBuilder.RenameTable(
                name: "RiskHdr",
                newName: "RiskHeaders");

            migrationBuilder.RenameTable(
                name: "RiskForms",
                newName: "RiskAssessmentForms");

            migrationBuilder.RenameTable(
                name: "RiskDtl",
                newName: "RiskDetails");

            migrationBuilder.RenameTable(
                name: "RiskControl",
                newName: "RiskControls");

            migrationBuilder.RenameTable(
                name: "RiskAnalizeLog",
                newName: "RiskAnalysisLogs");

            migrationBuilder.RenameTable(
                name: "RiskAnalize",
                newName: "RiskAnalyses");

            migrationBuilder.RenameTable(
                name: "RiskActions",
                newName: "RiskMitigationActions");

            migrationBuilder.RenameTable(
                name: "RelationPersVenture",
                newName: "VentureResponsibilities");

            migrationBuilder.RenameTable(
                name: "RelationOfficeVenture",
                newName: "VentureResponsibleUnits");

            migrationBuilder.RenameTable(
                name: "QFeatureEffects",
                newName: "EnvironmentalMeasurements");

            migrationBuilder.RenameTable(
                name: "ProcessDorehHdr",
                newName: "ProcessPeriods");

            migrationBuilder.RenameTable(
                name: "Probability",
                newName: "Probabilities");

            migrationBuilder.RenameTable(
                name: "ParameterFeatureEffects",
                newName: "EnvironmentalParameters");

            migrationBuilder.RenameTable(
                name: "OperationLog",
                newName: "OperationLogs");

            migrationBuilder.RenameTable(
                name: "JobHazardsPeriod",
                newName: "JobHazardPeriods");

            migrationBuilder.RenameTable(
                name: "JobHazardsHdr",
                newName: "JobHazards");

            migrationBuilder.RenameTable(
                name: "JobHazardsAnalize",
                newName: "JobHazardAnalyses");

            migrationBuilder.RenameTable(
                name: "JobHazardsAgent",
                newName: "JobHazardFactors");

            migrationBuilder.RenameTable(
                name: "Intensity",
                newName: "Intensities");

            migrationBuilder.RenameTable(
                name: "Impact",
                newName: "Impacts");

            migrationBuilder.RenameTable(
                name: "Imediacy",
                newName: "Urgencies");

            migrationBuilder.RenameTable(
                name: "IdentityHdr",
                newName: "RiskIdentifications");

            migrationBuilder.RenameTable(
                name: "IdentityComManage",
                newName: "IdentificationManagementComments");

            migrationBuilder.RenameTable(
                name: "IdentityComControl",
                newName: "IdentificationControlComments");

            migrationBuilder.RenameTable(
                name: "HdrStructure",
                newName: "ImportLayouts");

            migrationBuilder.RenameTable(
                name: "HazarsType",
                newName: "HazardTypes");

            migrationBuilder.RenameTable(
                name: "GradeRisk",
                newName: "RiskGrades");

            migrationBuilder.RenameTable(
                name: "ForceRisk",
                newName: "RiskSeverities");

            migrationBuilder.RenameTable(
                name: "FlwProcessBox",
                newName: "ProcessSteps");

            migrationBuilder.RenameTable(
                name: "EnvTemplateOffice",
                newName: "EnvironmentalTemplateUnits");

            migrationBuilder.RenameTable(
                name: "EnvTemplateFeature",
                newName: "EnvironmentalTemplateAspects");

            migrationBuilder.RenameTable(
                name: "EnvTemplateActivity",
                newName: "EnvironmentalTemplateActivities");

            migrationBuilder.RenameTable(
                name: "EnvFeatureDefault",
                newName: "EnvironmentalAspectDefaults");

            migrationBuilder.RenameTable(
                name: "EnvFeatureAndEffectsHdr",
                newName: "EnvironmentalAssessments");

            migrationBuilder.RenameTable(
                name: "EnvFeatureAndEffectsDtl",
                newName: "EnvironmentalAssessmentDetails");

            migrationBuilder.RenameTable(
                name: "EnvFeature",
                newName: "EnvironmentalAspects");

            migrationBuilder.RenameTable(
                name: "EnvEffectsList",
                newName: "EnvironmentalEffectLinks");

            migrationBuilder.RenameTable(
                name: "EnvEffects",
                newName: "EnvironmentalEffects");

            migrationBuilder.RenameTable(
                name: "EnvActivity",
                newName: "EnvironmentalActivities");

            migrationBuilder.RenameTable(
                name: "Durance",
                newName: "Durations");

            migrationBuilder.RenameTable(
                name: "DtlStructure",
                newName: "ImportFields");

            migrationBuilder.RenameTable(
                name: "DominoAffect",
                newName: "DominoEffects");

            migrationBuilder.RenameTable(
                name: "ControlHdr",
                newName: "ControlHeaders");

            migrationBuilder.RenameTable(
                name: "ControlDtl",
                newName: "ControlDetails");

            migrationBuilder.RenameTable(
                name: "Consequence",
                newName: "Consequences");

            migrationBuilder.RenameTable(
                name: "Complexity",
                newName: "Complexities");

            migrationBuilder.RenameTable(
                name: "Compatibility",
                newName: "Compatibilities");

            migrationBuilder.RenameTable(
                name: "Approach",
                newName: "Approaches");

            migrationBuilder.RenameTable(
                name: "AffectDomain",
                newName: "ImpactScopes");

            migrationBuilder.RenameTable(
                name: "AccessRiskForms",
                newName: "RiskFormPermissions");

            migrationBuilder.RenameColumn(
                name: "WorkFlow_TypeSend",
                table: "Workflows",
                newName: "SendType");

            migrationBuilder.RenameColumn(
                name: "WorkFlow_Time",
                table: "Workflows",
                newName: "Time");

            migrationBuilder.RenameColumn(
                name: "WorkFlow_IsRead",
                table: "Workflows",
                newName: "IsRead");

            migrationBuilder.RenameColumn(
                name: "WorkFlow_GetTime",
                table: "Workflows",
                newName: "ReceivedTime");

            migrationBuilder.RenameColumn(
                name: "WorkFlow_GetDate",
                table: "Workflows",
                newName: "ReceivedDate");

            migrationBuilder.RenameColumn(
                name: "WorkFlow_Date",
                table: "Workflows",
                newName: "Date");

            migrationBuilder.RenameColumn(
                name: "TblMaster_Fkey",
                table: "Workflows",
                newName: "MasterId");

            migrationBuilder.RenameColumn(
                name: "TblForms_Fkey",
                table: "Workflows",
                newName: "FormDefinitionId");

            migrationBuilder.RenameColumn(
                name: "TblDetail_Fkey",
                table: "Workflows",
                newName: "DetailId");

            migrationBuilder.RenameColumn(
                name: "FlwProcessBox_Fkey",
                table: "Workflows",
                newName: "ProcessStepId");

            migrationBuilder.RenameColumn(
                name: "WorkFlow_Pkey",
                table: "Workflows",
                newName: "Id");

            migrationBuilder.RenameIndex(
                name: "IX_WorkFlow_PositionGuid_TblForms_Fkey",
                table: "Workflows",
                newName: "IX_Workflows_PositionGuid_FormDefinitionId");

            migrationBuilder.RenameIndex(
                name: "IX_WorkFlow_PositionGuid_LegacyId",
                table: "Workflows",
                newName: "IX_Workflows_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_WorkFlow_PositionGuid_FlwProcessBox_Fkey",
                table: "Workflows",
                newName: "IX_Workflows_PositionGuid_ProcessStepId");

            migrationBuilder.RenameIndex(
                name: "IX_WorkFlow_Guid",
                table: "Workflows",
                newName: "IX_Workflows_Guid");

            migrationBuilder.RenameColumn(
                name: "StrategyId",
                table: "VentureStrategyImpacts",
                newName: "RiskStrategyId");

            migrationBuilder.RenameColumn(
                name: "ImpactItemId",
                table: "VentureStrategyImpacts",
                newName: "StrategyImpactItemId");

            migrationBuilder.RenameIndex(
                name: "IX_VentureStrategyImpact_PositionGuid_VentureId",
                table: "VentureStrategyImpacts",
                newName: "IX_VentureStrategyImpacts_PositionGuid_VentureId");

            migrationBuilder.RenameIndex(
                name: "IX_VentureStrategyImpact_PositionGuid_StrategyId",
                table: "VentureStrategyImpacts",
                newName: "IX_VentureStrategyImpacts_PositionGuid_RiskStrategyId");

            migrationBuilder.RenameIndex(
                name: "IX_VentureStrategyImpact_PositionGuid_LegacyId",
                table: "VentureStrategyImpacts",
                newName: "IX_VentureStrategyImpacts_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_VentureStrategyImpact_PositionGuid_ImpactItemId",
                table: "VentureStrategyImpacts",
                newName: "IX_VentureStrategyImpacts_PositionGuid_StrategyImpactItemId");

            migrationBuilder.RenameIndex(
                name: "IX_VentureStrategyImpact_Guid",
                table: "VentureStrategyImpacts",
                newName: "IX_VentureStrategyImpacts_Guid");

            migrationBuilder.RenameColumn(
                name: "Response_Type",
                table: "VentureResponses",
                newName: "ResponseType");

            migrationBuilder.RenameColumn(
                name: "ResponseDesc",
                table: "VentureResponses",
                newName: "ResponseDescription");

            migrationBuilder.RenameColumn(
                name: "VentureResponse_Pkey",
                table: "VentureResponses",
                newName: "Id");

            migrationBuilder.RenameIndex(
                name: "IX_VentureResponse_PositionGuid_LegacyId",
                table: "VentureResponses",
                newName: "IX_VentureResponses_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_VentureResponse_Guid",
                table: "VentureResponses",
                newName: "IX_VentureResponses_Guid");

            migrationBuilder.RenameColumn(
                name: "VRName",
                table: "VentureRelations",
                newName: "RelationName");

            migrationBuilder.RenameColumn(
                name: "VentureRelation_Pkey",
                table: "VentureRelations",
                newName: "Id");

            migrationBuilder.RenameIndex(
                name: "IX_VentureRelation_PositionGuid_LegacyId",
                table: "VentureRelations",
                newName: "IX_VentureRelations_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_VentureRelation_Guid",
                table: "VentureRelations",
                newName: "IX_VentureRelations_Guid");

            migrationBuilder.RenameColumn(
                name: "Venture_Ptype",
                table: "VenturePositiveFactors",
                newName: "VenturePtype");

            migrationBuilder.RenameColumn(
                name: "Venture_Fkey",
                table: "VenturePositiveFactors",
                newName: "VentureId");

            migrationBuilder.RenameColumn(
                name: "VenturePositive_Desc",
                table: "VenturePositiveFactors",
                newName: "Description");

            migrationBuilder.RenameColumn(
                name: "VenturePositive_Pkey",
                table: "VenturePositiveFactors",
                newName: "Id");

            migrationBuilder.RenameIndex(
                name: "IX_VenturePositive_PositionGuid_Venture_Fkey",
                table: "VenturePositiveFactors",
                newName: "IX_VenturePositiveFactors_PositionGuid_VentureId");

            migrationBuilder.RenameIndex(
                name: "IX_VenturePositive_PositionGuid_PositiveRiskTypeInsideId",
                table: "VenturePositiveFactors",
                newName: "IX_VenturePositiveFactors_PositionGuid_PositiveRiskTypeInsideId");

            migrationBuilder.RenameIndex(
                name: "IX_VenturePositive_PositionGuid_LegacyId",
                table: "VenturePositiveFactors",
                newName: "IX_VenturePositiveFactors_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_VenturePositive_Guid",
                table: "VenturePositiveFactors",
                newName: "IX_VenturePositiveFactors_Guid");

            migrationBuilder.RenameColumn(
                name: "VenturePeriod_Fkey",
                table: "VenturePeriods",
                newName: "RelatedId");

            migrationBuilder.RenameColumn(
                name: "PeriodDesc",
                table: "VenturePeriods",
                newName: "PeriodDescription");

            migrationBuilder.RenameColumn(
                name: "IsDisplay",
                table: "VenturePeriods",
                newName: "IsVisible");

            migrationBuilder.RenameColumn(
                name: "VenturePeriod_Pkey",
                table: "VenturePeriods",
                newName: "Id");

            migrationBuilder.RenameIndex(
                name: "IX_VenturePeriod_PositionGuid_LegacyId",
                table: "VenturePeriods",
                newName: "IX_VenturePeriods_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_VenturePeriod_Guid",
                table: "VenturePeriods",
                newName: "IX_VenturePeriods_Guid");

            migrationBuilder.RenameColumn(
                name: "ID",
                table: "VentureMerges",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "lastFlwProcBox_Fkey",
                table: "VentureMerges",
                newName: "LastProcessStepId");

            migrationBuilder.RenameColumn(
                name: "Venture_Fkey",
                table: "VentureMerges",
                newName: "VentureId");

            migrationBuilder.RenameColumn(
                name: "VentureMerge_Fkey",
                table: "VentureMerges",
                newName: "RelatedId");

            migrationBuilder.RenameIndex(
                name: "IX_VentureMerge_PositionGuid_VentureMerge_Fkey",
                table: "VentureMerges",
                newName: "IX_VentureMerges_PositionGuid_RelatedId");

            migrationBuilder.RenameIndex(
                name: "IX_VentureMerge_PositionGuid_Venture_Fkey",
                table: "VentureMerges",
                newName: "IX_VentureMerges_PositionGuid_VentureId");

            migrationBuilder.RenameIndex(
                name: "IX_VentureMerge_PositionGuid_LegacyId",
                table: "VentureMerges",
                newName: "IX_VentureMerges_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_VentureMerge_PositionGuid_lastFlwProcBox_Fkey",
                table: "VentureMerges",
                newName: "IX_VentureMerges_PositionGuid_LastProcessStepId");

            migrationBuilder.RenameIndex(
                name: "IX_VentureMerge_Guid",
                table: "VentureMerges",
                newName: "IX_VentureMerges_Guid");

            migrationBuilder.RenameColumn(
                name: "VentureControli_Desc",
                table: "VentureControlTypes",
                newName: "ControlDescription");

            migrationBuilder.RenameColumn(
                name: "VentureControliType_Pkey",
                table: "VentureControlTypes",
                newName: "Id");

            migrationBuilder.RenameIndex(
                name: "IX_VentureControliType_PositionGuid_LegacyId",
                table: "VentureControlTypes",
                newName: "IX_VentureControlTypes_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_VentureControliType_Guid",
                table: "VentureControlTypes",
                newName: "IX_VentureControlTypes_Guid");

            migrationBuilder.RenameColumn(
                name: "VentureControliState_Pkey",
                table: "VentureControlStatuses",
                newName: "Id");

            migrationBuilder.RenameIndex(
                name: "IX_VentureControliState_PositionGuid_LegacyId",
                table: "VentureControlStatuses",
                newName: "IX_VentureControlStatuses_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_VentureControliState_Guid",
                table: "VentureControlStatuses",
                newName: "IX_VentureControlStatuses_Guid");

            migrationBuilder.RenameColumn(
                name: "Venture_Fkey",
                table: "VentureControls",
                newName: "VentureId");

            migrationBuilder.RenameColumn(
                name: "VentureControli_Desc",
                table: "VentureControls",
                newName: "Description");

            migrationBuilder.RenameColumn(
                name: "VentureControliType_Fkey",
                table: "VentureControls",
                newName: "VentureControlTypeId");

            migrationBuilder.RenameColumn(
                name: "VentureControliState_Fkey",
                table: "VentureControls",
                newName: "VentureControlStatusId");

            migrationBuilder.RenameColumn(
                name: "VentureControliStateDesc",
                table: "VentureControls",
                newName: "ControlStatusDescription");

            migrationBuilder.RenameColumn(
                name: "TblFormsId",
                table: "VentureControls",
                newName: "FormDefinitionId");

            migrationBuilder.RenameColumn(
                name: "Duplicated_Fkey",
                table: "VentureControls",
                newName: "DuplicatedId");

            migrationBuilder.RenameColumn(
                name: "DateAction",
                table: "VentureControls",
                newName: "ActionDate");

            migrationBuilder.RenameColumn(
                name: "VentureControli_Pkey",
                table: "VentureControls",
                newName: "Id");

            migrationBuilder.RenameIndex(
                name: "IX_VentureControli_PositionGuid_VentureControliType_Fkey",
                table: "VentureControls",
                newName: "IX_VentureControls_PositionGuid_VentureControlTypeId");

            migrationBuilder.RenameIndex(
                name: "IX_VentureControli_PositionGuid_VentureControliState_Fkey",
                table: "VentureControls",
                newName: "IX_VentureControls_PositionGuid_VentureControlStatusId");

            migrationBuilder.RenameIndex(
                name: "IX_VentureControli_PositionGuid_Venture_Fkey",
                table: "VentureControls",
                newName: "IX_VentureControls_PositionGuid_VentureId");

            migrationBuilder.RenameIndex(
                name: "IX_VentureControli_PositionGuid_TblFormsId",
                table: "VentureControls",
                newName: "IX_VentureControls_PositionGuid_FormDefinitionId");

            migrationBuilder.RenameIndex(
                name: "IX_VentureControli_PositionGuid_LegacyId",
                table: "VentureControls",
                newName: "IX_VentureControls_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_VentureControli_Guid",
                table: "VentureControls",
                newName: "IX_VentureControls_Guid");

            migrationBuilder.RenameColumn(
                name: "TblFormsId",
                table: "VentureColumns",
                newName: "FormDefinitionId");

            migrationBuilder.RenameIndex(
                name: "IX_VentureColumnName_PositionGuid_TblFormsId",
                table: "VentureColumns",
                newName: "IX_VentureColumns_PositionGuid_FormDefinitionId");

            migrationBuilder.RenameIndex(
                name: "IX_VentureColumnName_PositionGuid_LegacyId",
                table: "VentureColumns",
                newName: "IX_VentureColumns_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_VentureColumnName_Guid",
                table: "VentureColumns",
                newName: "IX_VentureColumns_Guid");

            migrationBuilder.RenameColumn(
                name: "Venture_Fkey",
                table: "VentureAnalyses",
                newName: "VentureId");

            migrationBuilder.RenameColumn(
                name: "VenturePeriod_Fkey",
                table: "VentureAnalyses",
                newName: "VenturePeriodId");

            migrationBuilder.RenameColumn(
                name: "TypeSend",
                table: "VentureAnalyses",
                newName: "SendType");

            migrationBuilder.RenameColumn(
                name: "TblProbability_Fkey",
                table: "VentureAnalyses",
                newName: "VentureProbabilityId");

            migrationBuilder.RenameColumn(
                name: "ProcessDorehHdr_Fkey",
                table: "VentureAnalyses",
                newName: "ProcessPeriodId");

            migrationBuilder.RenameColumn(
                name: "Intensity_Fkey",
                table: "VentureAnalyses",
                newName: "IntensityId");

            migrationBuilder.RenameColumn(
                name: "Impact_Fkey",
                table: "VentureAnalyses",
                newName: "ImpactId");

            migrationBuilder.RenameColumn(
                name: "Imediacy_Fkey",
                table: "VentureAnalyses",
                newName: "UrgencyId");

            migrationBuilder.RenameColumn(
                name: "FlwProcessBox_Fkey",
                table: "VentureAnalyses",
                newName: "ProcessStepId");

            migrationBuilder.RenameColumn(
                name: "Durance_Fkey",
                table: "VentureAnalyses",
                newName: "DurationId");

            migrationBuilder.RenameColumn(
                name: "DominoAffectId",
                table: "VentureAnalyses",
                newName: "DominoEffectId");

            migrationBuilder.RenameColumn(
                name: "Complexity_Fkey",
                table: "VentureAnalyses",
                newName: "ComplexityId");

            migrationBuilder.RenameColumn(
                name: "Compatibility_Fkey",
                table: "VentureAnalyses",
                newName: "CompatibilityId");

            migrationBuilder.RenameColumn(
                name: "AffectDomainId",
                table: "VentureAnalyses",
                newName: "ImpactScopeId");

            migrationBuilder.RenameColumn(
                name: "VentureAnalize_Pkey",
                table: "VentureAnalyses",
                newName: "Id");

            migrationBuilder.RenameIndex(
                name: "IX_VentureAnalize_PositionGuid_VenturePeriod_Fkey",
                table: "VentureAnalyses",
                newName: "IX_VentureAnalyses_PositionGuid_VenturePeriodId");

            migrationBuilder.RenameIndex(
                name: "IX_VentureAnalize_PositionGuid_Venture_Fkey",
                table: "VentureAnalyses",
                newName: "IX_VentureAnalyses_PositionGuid_VentureId");

            migrationBuilder.RenameIndex(
                name: "IX_VentureAnalize_PositionGuid_TblProbability_Fkey",
                table: "VentureAnalyses",
                newName: "IX_VentureAnalyses_PositionGuid_VentureProbabilityId");

            migrationBuilder.RenameIndex(
                name: "IX_VentureAnalize_PositionGuid_ProcessDorehHdr_Fkey",
                table: "VentureAnalyses",
                newName: "IX_VentureAnalyses_PositionGuid_ProcessPeriodId");

            migrationBuilder.RenameIndex(
                name: "IX_VentureAnalize_PositionGuid_LegacyId",
                table: "VentureAnalyses",
                newName: "IX_VentureAnalyses_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_VentureAnalize_PositionGuid_Intensity_Fkey",
                table: "VentureAnalyses",
                newName: "IX_VentureAnalyses_PositionGuid_IntensityId");

            migrationBuilder.RenameIndex(
                name: "IX_VentureAnalize_PositionGuid_Impact_Fkey",
                table: "VentureAnalyses",
                newName: "IX_VentureAnalyses_PositionGuid_ImpactId");

            migrationBuilder.RenameIndex(
                name: "IX_VentureAnalize_PositionGuid_Imediacy_Fkey",
                table: "VentureAnalyses",
                newName: "IX_VentureAnalyses_PositionGuid_UrgencyId");

            migrationBuilder.RenameIndex(
                name: "IX_VentureAnalize_PositionGuid_FlwProcessBox_Fkey",
                table: "VentureAnalyses",
                newName: "IX_VentureAnalyses_PositionGuid_ProcessStepId");

            migrationBuilder.RenameIndex(
                name: "IX_VentureAnalize_PositionGuid_Durance_Fkey",
                table: "VentureAnalyses",
                newName: "IX_VentureAnalyses_PositionGuid_DurationId");

            migrationBuilder.RenameIndex(
                name: "IX_VentureAnalize_PositionGuid_DominoAffectId",
                table: "VentureAnalyses",
                newName: "IX_VentureAnalyses_PositionGuid_DominoEffectId");

            migrationBuilder.RenameIndex(
                name: "IX_VentureAnalize_PositionGuid_Complexity_Fkey",
                table: "VentureAnalyses",
                newName: "IX_VentureAnalyses_PositionGuid_ComplexityId");

            migrationBuilder.RenameIndex(
                name: "IX_VentureAnalize_PositionGuid_Compatibility_Fkey",
                table: "VentureAnalyses",
                newName: "IX_VentureAnalyses_PositionGuid_CompatibilityId");

            migrationBuilder.RenameIndex(
                name: "IX_VentureAnalize_PositionGuid_AffectDomainId",
                table: "VentureAnalyses",
                newName: "IX_VentureAnalyses_PositionGuid_ImpactScopeId");

            migrationBuilder.RenameIndex(
                name: "IX_VentureAnalize_Guid",
                table: "VentureAnalyses",
                newName: "IX_VentureAnalyses_Guid");

            migrationBuilder.RenameColumn(
                name: "Venture_Fkey",
                table: "VentureAgents",
                newName: "VentureId");

            migrationBuilder.RenameColumn(
                name: "VentureAgent_Desc",
                table: "VentureAgents",
                newName: "Description");

            migrationBuilder.RenameColumn(
                name: "VentureAgent_Pkey",
                table: "VentureAgents",
                newName: "Id");

            migrationBuilder.RenameIndex(
                name: "IX_VentureAgent_PositionGuid_Venture_Fkey",
                table: "VentureAgents",
                newName: "IX_VentureAgents_PositionGuid_VentureId");

            migrationBuilder.RenameIndex(
                name: "IX_VentureAgent_PositionGuid_LegacyId",
                table: "VentureAgents",
                newName: "IX_VentureAgents_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_VentureAgent_PositionGuid_AgentRiskTypeInsideId",
                table: "VentureAgents",
                newName: "IX_VentureAgents_PositionGuid_AgentRiskTypeInsideId");

            migrationBuilder.RenameIndex(
                name: "IX_VentureAgent_Guid",
                table: "VentureAgents",
                newName: "IX_VentureAgents_Guid");

            migrationBuilder.RenameColumn(
                name: "Vtype",
                table: "Ventures",
                newName: "VentureType");

            migrationBuilder.RenameColumn(
                name: "VentureResponse_Fkey",
                table: "Ventures",
                newName: "VentureResponseId");

            migrationBuilder.RenameColumn(
                name: "TypeSend",
                table: "Ventures",
                newName: "SendType");

            migrationBuilder.RenameColumn(
                name: "RiskTypeInside_Fkey",
                table: "Ventures",
                newName: "InternalRiskTypeId");

            migrationBuilder.RenameColumn(
                name: "ProcessDorehHdr_Fkey",
                table: "Ventures",
                newName: "ProcessPeriodId");

            migrationBuilder.RenameColumn(
                name: "Period_Fkey",
                table: "Ventures",
                newName: "PeriodId");

            migrationBuilder.RenameColumn(
                name: "Impact_Fkey",
                table: "Ventures",
                newName: "ImpactId");

            migrationBuilder.RenameColumn(
                name: "FlwProcessBox_Fkey",
                table: "Ventures",
                newName: "ProcessStepId");

            migrationBuilder.RenameColumn(
                name: "Descript",
                table: "Ventures",
                newName: "Description");

            migrationBuilder.RenameColumn(
                name: "Venture_Pkey",
                table: "Ventures",
                newName: "Id");

            migrationBuilder.RenameIndex(
                name: "IX_Venture_PositionGuid_VentureResponse_Fkey",
                table: "Ventures",
                newName: "IX_Ventures_PositionGuid_VentureResponseId");

            migrationBuilder.RenameIndex(
                name: "IX_Venture_PositionGuid_RiskTypeInside_Fkey",
                table: "Ventures",
                newName: "IX_Ventures_PositionGuid_InternalRiskTypeId");

            migrationBuilder.RenameIndex(
                name: "IX_Venture_PositionGuid_ProcessDorehHdr_Fkey",
                table: "Ventures",
                newName: "IX_Ventures_PositionGuid_ProcessPeriodId");

            migrationBuilder.RenameIndex(
                name: "IX_Venture_PositionGuid_Period_Fkey",
                table: "Ventures",
                newName: "IX_Ventures_PositionGuid_PeriodId");

            migrationBuilder.RenameIndex(
                name: "IX_Venture_PositionGuid_LegacyId",
                table: "Ventures",
                newName: "IX_Ventures_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_Venture_PositionGuid_Impact_Fkey",
                table: "Ventures",
                newName: "IX_Ventures_PositionGuid_ImpactId");

            migrationBuilder.RenameIndex(
                name: "IX_Venture_PositionGuid_FlwProcessBox_Fkey",
                table: "Ventures",
                newName: "IX_Ventures_PositionGuid_ProcessStepId");

            migrationBuilder.RenameIndex(
                name: "IX_Venture_Guid",
                table: "Ventures",
                newName: "IX_Ventures_Guid");

            migrationBuilder.RenameColumn(
                name: "TblForms_Desc",
                table: "FormDefinitions",
                newName: "Description");

            migrationBuilder.RenameColumn(
                name: "TblForms_Pkey",
                table: "FormDefinitions",
                newName: "Id");

            migrationBuilder.RenameIndex(
                name: "IX_TblForms_PositionGuid_LegacyId",
                table: "FormDefinitions",
                newName: "IX_FormDefinitions_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_TblForms_Guid",
                table: "FormDefinitions",
                newName: "IX_FormDefinitions_Guid");

            migrationBuilder.RenameColumn(
                name: "RiskHdr_Fkey",
                table: "RiskConversions",
                newName: "RiskHeaderId");

            migrationBuilder.RenameColumn(
                name: "RiskActionsPerior",
                table: "RiskConversions",
                newName: "PriorMitigationActions");

            migrationBuilder.RenameColumn(
                name: "RiskActions",
                table: "RiskConversions",
                newName: "MitigationActions");

            migrationBuilder.RenameColumn(
                name: "TblConvertRisk_Pkey",
                table: "RiskConversions",
                newName: "Id");

            migrationBuilder.RenameIndex(
                name: "IX_TblConvertRisk_PositionGuid_RiskHdr_Fkey",
                table: "RiskConversions",
                newName: "IX_RiskConversions_PositionGuid_RiskHeaderId");

            migrationBuilder.RenameIndex(
                name: "IX_TblConvertRisk_PositionGuid_LegacyId",
                table: "RiskConversions",
                newName: "IX_RiskConversions_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_TblConvertRisk_Guid",
                table: "RiskConversions",
                newName: "IX_RiskConversions_Guid");

            migrationBuilder.RenameColumn(
                name: "VentureColumnNameId",
                table: "VentureProbabilities",
                newName: "VentureColumnId");

            migrationBuilder.RenameColumn(
                name: "ProbabilityNo",
                table: "VentureProbabilities",
                newName: "ProbabilityNumber");

            migrationBuilder.RenameColumn(
                name: "ProbabilityDesc",
                table: "VentureProbabilities",
                newName: "ProbabilityDescription");

            migrationBuilder.RenameColumn(
                name: "Probability_Pkey",
                table: "VentureProbabilities",
                newName: "Id");

            migrationBuilder.RenameIndex(
                name: "IX_Tbl_Probability_PositionGuid_VentureColumnNameId",
                table: "VentureProbabilities",
                newName: "IX_VentureProbabilities_PositionGuid_VentureColumnId");

            migrationBuilder.RenameIndex(
                name: "IX_Tbl_Probability_PositionGuid_LegacyId",
                table: "VentureProbabilities",
                newName: "IX_VentureProbabilities_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_Tbl_Probability_Guid",
                table: "VentureProbabilities",
                newName: "IX_VentureProbabilities_Guid");

            migrationBuilder.RenameColumn(
                name: "QSPM_Score",
                table: "RiskStrategies",
                newName: "QSPMScore");

            migrationBuilder.RenameIndex(
                name: "IX_Strategies_PositionGuid_LegacyId",
                table: "RiskStrategies",
                newName: "IX_RiskStrategies_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_Strategies_Guid",
                table: "RiskStrategies",
                newName: "IX_RiskStrategies_Guid");

            migrationBuilder.RenameIndex(
                name: "IX_StraImpactItem_PositionGuid_LegacyId",
                table: "StrategyImpactItems",
                newName: "IX_StrategyImpactItems_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_StraImpactItem_Guid",
                table: "StrategyImpactItems",
                newName: "IX_StrategyImpactItems_Guid");

            migrationBuilder.RenameColumn(
                name: "RiskTypeInside_Type",
                table: "InternalRiskTypes",
                newName: "Type");

            migrationBuilder.RenameColumn(
                name: "RiskTypeInside_Desc",
                table: "InternalRiskTypes",
                newName: "Description");

            migrationBuilder.RenameColumn(
                name: "RiskTypeInside_Comment2",
                table: "InternalRiskTypes",
                newName: "Comment2");

            migrationBuilder.RenameColumn(
                name: "RiskTypeInside_Comment1",
                table: "InternalRiskTypes",
                newName: "Comment1");

            migrationBuilder.RenameColumn(
                name: "RiskTypeInside_Pkey",
                table: "InternalRiskTypes",
                newName: "Id");

            migrationBuilder.RenameIndex(
                name: "IX_RiskTypeInside_PositionGuid_LegacyId",
                table: "InternalRiskTypes",
                newName: "IX_InternalRiskTypes_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_RiskTypeInside_Guid",
                table: "InternalRiskTypes",
                newName: "IX_InternalRiskTypes_Guid");

            migrationBuilder.RenameIndex(
                name: "IX_RiskType_PositionGuid_Title",
                table: "RiskTypes",
                newName: "IX_RiskTypes_PositionGuid_Title");

            migrationBuilder.RenameIndex(
                name: "IX_RiskType_PositionGuid_LegacyId",
                table: "RiskTypes",
                newName: "IX_RiskTypes_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_RiskType_Guid",
                table: "RiskTypes",
                newName: "IX_RiskTypes_Guid");

            migrationBuilder.RenameColumn(
                name: "RiskType_Fkey",
                table: "RiskRecords",
                newName: "RiskTypeId");

            migrationBuilder.RenameColumn(
                name: "RiskTypeInside_Fkey",
                table: "RiskRecords",
                newName: "InternalRiskTypeId");

            migrationBuilder.RenameColumn(
                name: "RiskMain_pType",
                table: "RiskRecords",
                newName: "ProcessType");

            migrationBuilder.RenameColumn(
                name: "RiskMain_TimeRisk",
                table: "RiskRecords",
                newName: "TimeRisk");

            migrationBuilder.RenameColumn(
                name: "RiskMain_Payamad3",
                table: "RiskRecords",
                newName: "ThirdConsequence");

            migrationBuilder.RenameColumn(
                name: "RiskMain_Payamad2",
                table: "RiskRecords",
                newName: "SecondConsequence");

            migrationBuilder.RenameColumn(
                name: "RiskMain_Payamad1",
                table: "RiskRecords",
                newName: "FirstConsequence");

            migrationBuilder.RenameColumn(
                name: "RiskMain_LocationType",
                table: "RiskRecords",
                newName: "LocationType");

            migrationBuilder.RenameColumn(
                name: "RiskMain_Identity",
                table: "RiskRecords",
                newName: "Identity");

            migrationBuilder.RenameColumn(
                name: "RiskMain_GroupDesc",
                table: "RiskRecords",
                newName: "GroupDescription");

            migrationBuilder.RenameColumn(
                name: "RiskMain_Desc",
                table: "RiskRecords",
                newName: "Description");

            migrationBuilder.RenameColumn(
                name: "RiskMain_Date",
                table: "RiskRecords",
                newName: "Date");

            migrationBuilder.RenameColumn(
                name: "RiskMain_Comment",
                table: "RiskRecords",
                newName: "Comment");

            migrationBuilder.RenameColumn(
                name: "RiskForms_Fkey",
                table: "RiskRecords",
                newName: "RiskAssessmentFormId");

            migrationBuilder.RenameColumn(
                name: "RiskMain_Pkey",
                table: "RiskRecords",
                newName: "Id");

            migrationBuilder.RenameIndex(
                name: "IX_RiskMain_PositionGuid_RiskTypeInside_Fkey",
                table: "RiskRecords",
                newName: "IX_RiskRecords_PositionGuid_InternalRiskTypeId");

            migrationBuilder.RenameIndex(
                name: "IX_RiskMain_PositionGuid_RiskType_Fkey",
                table: "RiskRecords",
                newName: "IX_RiskRecords_PositionGuid_RiskTypeId");

            migrationBuilder.RenameIndex(
                name: "IX_RiskMain_PositionGuid_RiskForms_Fkey",
                table: "RiskRecords",
                newName: "IX_RiskRecords_PositionGuid_RiskAssessmentFormId");

            migrationBuilder.RenameIndex(
                name: "IX_RiskMain_PositionGuid_LegacyId",
                table: "RiskRecords",
                newName: "IX_RiskRecords_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_RiskMain_Guid",
                table: "RiskRecords",
                newName: "IX_RiskRecords_Guid");

            migrationBuilder.RenameColumn(
                name: "RiskHdr_No",
                table: "RiskHeaders",
                newName: "Number");

            migrationBuilder.RenameColumn(
                name: "RiskHdr_Date",
                table: "RiskHeaders",
                newName: "Date");

            migrationBuilder.RenameColumn(
                name: "RiskForms_Fkey",
                table: "RiskHeaders",
                newName: "RiskAssessmentFormId");

            migrationBuilder.RenameColumn(
                name: "ProcessDorehHdr_Fkey",
                table: "RiskHeaders",
                newName: "ProcessPeriodId");

            migrationBuilder.RenameColumn(
                name: "FormHdrOuter_Fkey",
                table: "RiskHeaders",
                newName: "ExternalFormHeaderId");

            migrationBuilder.RenameColumn(
                name: "FlwProcessBox_Fkey",
                table: "RiskHeaders",
                newName: "ProcessStepId");

            migrationBuilder.RenameColumn(
                name: "RiskHdr_Pkey",
                table: "RiskHeaders",
                newName: "Id");

            migrationBuilder.RenameIndex(
                name: "IX_RiskHdr_PositionGuid_RiskForms_Fkey",
                table: "RiskHeaders",
                newName: "IX_RiskHeaders_PositionGuid_RiskAssessmentFormId");

            migrationBuilder.RenameIndex(
                name: "IX_RiskHdr_PositionGuid_ProcessDorehHdr_Fkey",
                table: "RiskHeaders",
                newName: "IX_RiskHeaders_PositionGuid_ProcessPeriodId");

            migrationBuilder.RenameIndex(
                name: "IX_RiskHdr_PositionGuid_LegacyId",
                table: "RiskHeaders",
                newName: "IX_RiskHeaders_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_RiskHdr_PositionGuid_FlwProcessBox_Fkey",
                table: "RiskHeaders",
                newName: "IX_RiskHeaders_PositionGuid_ProcessStepId");

            migrationBuilder.RenameIndex(
                name: "IX_RiskHdr_Guid",
                table: "RiskHeaders",
                newName: "IX_RiskHeaders_Guid");

            migrationBuilder.RenameColumn(
                name: "RiskForms_Name",
                table: "RiskAssessmentForms",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "RiskForms_Pkey",
                table: "RiskAssessmentForms",
                newName: "Id");

            migrationBuilder.RenameIndex(
                name: "IX_RiskForms_PositionGuid_LegacyId",
                table: "RiskAssessmentForms",
                newName: "IX_RiskAssessmentForms_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_RiskForms_Guid",
                table: "RiskAssessmentForms",
                newName: "IX_RiskAssessmentForms_Guid");

            migrationBuilder.RenameColumn(
                name: "RiskType_Fkey",
                table: "RiskDetails",
                newName: "RiskTypeId");

            migrationBuilder.RenameColumn(
                name: "RiskHdr_Fkey",
                table: "RiskDetails",
                newName: "RiskHeaderId");

            migrationBuilder.RenameColumn(
                name: "RiskDtl_Desc",
                table: "RiskDetails",
                newName: "Description");

            migrationBuilder.RenameColumn(
                name: "RiskDtl_AmelType",
                table: "RiskDetails",
                newName: "AmelType");

            migrationBuilder.RenameColumn(
                name: "Probability_Fkey",
                table: "RiskDetails",
                newName: "ProbabilityId");

            migrationBuilder.RenameColumn(
                name: "FormOuter_Fkey",
                table: "RiskDetails",
                newName: "ExternalFormId");

            migrationBuilder.RenameColumn(
                name: "Consequence_Fkey",
                table: "RiskDetails",
                newName: "ConsequenceId");

            migrationBuilder.RenameColumn(
                name: "Approach_ListFkey",
                table: "RiskDetails",
                newName: "ApproachIds");

            migrationBuilder.RenameColumn(
                name: "RiskDtl_Pkey",
                table: "RiskDetails",
                newName: "Id");

            migrationBuilder.RenameIndex(
                name: "IX_RiskDtl_PositionGuid_RiskType_Fkey",
                table: "RiskDetails",
                newName: "IX_RiskDetails_PositionGuid_RiskTypeId");

            migrationBuilder.RenameIndex(
                name: "IX_RiskDtl_PositionGuid_RiskHdr_Fkey",
                table: "RiskDetails",
                newName: "IX_RiskDetails_PositionGuid_RiskHeaderId");

            migrationBuilder.RenameIndex(
                name: "IX_RiskDtl_PositionGuid_Probability_Fkey",
                table: "RiskDetails",
                newName: "IX_RiskDetails_PositionGuid_ProbabilityId");

            migrationBuilder.RenameIndex(
                name: "IX_RiskDtl_PositionGuid_LegacyId",
                table: "RiskDetails",
                newName: "IX_RiskDetails_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_RiskDtl_PositionGuid_Consequence_Fkey",
                table: "RiskDetails",
                newName: "IX_RiskDetails_PositionGuid_ConsequenceId");

            migrationBuilder.RenameIndex(
                name: "IX_RiskDtl_Guid",
                table: "RiskDetails",
                newName: "IX_RiskDetails_Guid");

            migrationBuilder.RenameColumn(
                name: "TblMaster_Fkey",
                table: "RiskControls",
                newName: "MasterId");

            migrationBuilder.RenameColumn(
                name: "RiskMain_Fkey",
                table: "RiskControls",
                newName: "RiskRecordId");

            migrationBuilder.RenameColumn(
                name: "RiskControl_pType",
                table: "RiskControls",
                newName: "ProcessType");

            migrationBuilder.RenameColumn(
                name: "RiskControl_Comment",
                table: "RiskControls",
                newName: "Comment");

            migrationBuilder.RenameColumn(
                name: "RiskAnalize_Fkey",
                table: "RiskControls",
                newName: "RiskAnalysisId");

            migrationBuilder.RenameColumn(
                name: "RiskControl_Pkey",
                table: "RiskControls",
                newName: "Id");

            migrationBuilder.RenameIndex(
                name: "IX_RiskControl_PositionGuid_RiskMain_Fkey",
                table: "RiskControls",
                newName: "IX_RiskControls_PositionGuid_RiskRecordId");

            migrationBuilder.RenameIndex(
                name: "IX_RiskControl_PositionGuid_RiskAnalize_Fkey",
                table: "RiskControls",
                newName: "IX_RiskControls_PositionGuid_RiskAnalysisId");

            migrationBuilder.RenameIndex(
                name: "IX_RiskControl_PositionGuid_LegacyId",
                table: "RiskControls",
                newName: "IX_RiskControls_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_RiskControl_Guid",
                table: "RiskControls",
                newName: "IX_RiskControls_Guid");

            migrationBuilder.RenameColumn(
                name: "RiskMain_Fkey",
                table: "RiskAnalysisLogs",
                newName: "RiskRecordId");

            migrationBuilder.RenameColumn(
                name: "RiskAnalize_Fkey",
                table: "RiskAnalysisLogs",
                newName: "RiskAnalysisId");

            migrationBuilder.RenameColumn(
                name: "RiskAnalize_BeforeDate",
                table: "RiskAnalysisLogs",
                newName: "PreviousAnalysisDate");

            migrationBuilder.RenameColumn(
                name: "RiskAnalize_AfterDate",
                table: "RiskAnalysisLogs",
                newName: "NewAnalysisDate");

            migrationBuilder.RenameColumn(
                name: "RiskAnalizeLog_Date",
                table: "RiskAnalysisLogs",
                newName: "Date");

            migrationBuilder.RenameColumn(
                name: "ProcessDorehHdr_Fkey",
                table: "RiskAnalysisLogs",
                newName: "ProcessPeriodId");

            migrationBuilder.RenameColumn(
                name: "Probability_BeforeFkey",
                table: "RiskAnalysisLogs",
                newName: "ProbabilityBeforeId");

            migrationBuilder.RenameColumn(
                name: "FlwProcessBox_Fkey",
                table: "RiskAnalysisLogs",
                newName: "ProcessStepId");

            migrationBuilder.RenameColumn(
                name: "Consequence_BeforeFkey",
                table: "RiskAnalysisLogs",
                newName: "ConsequenceBeforeId");

            migrationBuilder.RenameColumn(
                name: "Consequence_AfterFkey",
                table: "RiskAnalysisLogs",
                newName: "ConsequenceAfterId");

            migrationBuilder.RenameColumn(
                name: "Approach_BeforeListFkey",
                table: "RiskAnalysisLogs",
                newName: "PreviousApproachIds");

            migrationBuilder.RenameColumn(
                name: "Approach_AfterListFkey",
                table: "RiskAnalysisLogs",
                newName: "NewApproachIds");

            migrationBuilder.RenameColumn(
                name: "RiskAnalizeLog_Pkey",
                table: "RiskAnalysisLogs",
                newName: "Id");

            migrationBuilder.RenameIndex(
                name: "IX_RiskAnalizeLog_PositionGuid_RiskMain_Fkey",
                table: "RiskAnalysisLogs",
                newName: "IX_RiskAnalysisLogs_PositionGuid_RiskRecordId");

            migrationBuilder.RenameIndex(
                name: "IX_RiskAnalizeLog_PositionGuid_RiskAnalize_Fkey",
                table: "RiskAnalysisLogs",
                newName: "IX_RiskAnalysisLogs_PositionGuid_RiskAnalysisId");

            migrationBuilder.RenameIndex(
                name: "IX_RiskAnalizeLog_PositionGuid_ProcessDorehHdr_Fkey",
                table: "RiskAnalysisLogs",
                newName: "IX_RiskAnalysisLogs_PositionGuid_ProcessPeriodId");

            migrationBuilder.RenameIndex(
                name: "IX_RiskAnalizeLog_PositionGuid_Probability_BeforeFkey",
                table: "RiskAnalysisLogs",
                newName: "IX_RiskAnalysisLogs_PositionGuid_ProbabilityBeforeId");

            migrationBuilder.RenameIndex(
                name: "IX_RiskAnalizeLog_PositionGuid_LegacyId",
                table: "RiskAnalysisLogs",
                newName: "IX_RiskAnalysisLogs_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_RiskAnalizeLog_PositionGuid_FlwProcessBox_Fkey",
                table: "RiskAnalysisLogs",
                newName: "IX_RiskAnalysisLogs_PositionGuid_ProcessStepId");

            migrationBuilder.RenameIndex(
                name: "IX_RiskAnalizeLog_PositionGuid_Consequence_BeforeFkey",
                table: "RiskAnalysisLogs",
                newName: "IX_RiskAnalysisLogs_PositionGuid_ConsequenceBeforeId");

            migrationBuilder.RenameIndex(
                name: "IX_RiskAnalizeLog_PositionGuid_Consequence_AfterFkey",
                table: "RiskAnalysisLogs",
                newName: "IX_RiskAnalysisLogs_PositionGuid_ConsequenceAfterId");

            migrationBuilder.RenameIndex(
                name: "IX_RiskAnalizeLog_Guid",
                table: "RiskAnalysisLogs",
                newName: "IX_RiskAnalysisLogs_Guid");

            migrationBuilder.RenameColumn(
                name: "RiskMain_Fkey",
                table: "RiskAnalyses",
                newName: "RiskRecordId");

            migrationBuilder.RenameColumn(
                name: "RiskAnalize_No",
                table: "RiskAnalyses",
                newName: "Number");

            migrationBuilder.RenameColumn(
                name: "RiskAnalize_Date",
                table: "RiskAnalyses",
                newName: "Date");

            migrationBuilder.RenameColumn(
                name: "ProcessDorehHdr_Fkey",
                table: "RiskAnalyses",
                newName: "ProcessPeriodId");

            migrationBuilder.RenameColumn(
                name: "Probability_Fkey",
                table: "RiskAnalyses",
                newName: "ProbabilityId");

            migrationBuilder.RenameColumn(
                name: "FlwProcessBox_Fkey",
                table: "RiskAnalyses",
                newName: "ProcessStepId");

            migrationBuilder.RenameColumn(
                name: "Consequence_Fkey",
                table: "RiskAnalyses",
                newName: "ConsequenceId");

            migrationBuilder.RenameColumn(
                name: "Approach_ListFkey",
                table: "RiskAnalyses",
                newName: "ApproachIds");

            migrationBuilder.RenameColumn(
                name: "RiskAnalize_Pkey",
                table: "RiskAnalyses",
                newName: "Id");

            migrationBuilder.RenameIndex(
                name: "IX_RiskAnalize_PositionGuid_RiskMain_Fkey",
                table: "RiskAnalyses",
                newName: "IX_RiskAnalyses_PositionGuid_RiskRecordId");

            migrationBuilder.RenameIndex(
                name: "IX_RiskAnalize_PositionGuid_ProcessDorehHdr_Fkey",
                table: "RiskAnalyses",
                newName: "IX_RiskAnalyses_PositionGuid_ProcessPeriodId");

            migrationBuilder.RenameIndex(
                name: "IX_RiskAnalize_PositionGuid_Probability_Fkey",
                table: "RiskAnalyses",
                newName: "IX_RiskAnalyses_PositionGuid_ProbabilityId");

            migrationBuilder.RenameIndex(
                name: "IX_RiskAnalize_PositionGuid_LegacyId",
                table: "RiskAnalyses",
                newName: "IX_RiskAnalyses_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_RiskAnalize_PositionGuid_FlwProcessBox_Fkey",
                table: "RiskAnalyses",
                newName: "IX_RiskAnalyses_PositionGuid_ProcessStepId");

            migrationBuilder.RenameIndex(
                name: "IX_RiskAnalize_PositionGuid_Consequence_Fkey",
                table: "RiskAnalyses",
                newName: "IX_RiskAnalyses_PositionGuid_ConsequenceId");

            migrationBuilder.RenameIndex(
                name: "IX_RiskAnalize_Guid",
                table: "RiskAnalyses",
                newName: "IX_RiskAnalyses_Guid");

            migrationBuilder.RenameColumn(
                name: "RiskDtl_Fkey",
                table: "RiskMitigationActions",
                newName: "RiskDetailId");

            migrationBuilder.RenameColumn(
                name: "RiskActions_State",
                table: "RiskMitigationActions",
                newName: "State");

            migrationBuilder.RenameColumn(
                name: "RiskActions_Desc",
                table: "RiskMitigationActions",
                newName: "Description");

            migrationBuilder.RenameColumn(
                name: "RiskActions_Pkey",
                table: "RiskMitigationActions",
                newName: "Id");

            migrationBuilder.RenameIndex(
                name: "IX_RiskActions_PositionGuid_RiskDtl_Fkey",
                table: "RiskMitigationActions",
                newName: "IX_RiskMitigationActions_PositionGuid_RiskDetailId");

            migrationBuilder.RenameIndex(
                name: "IX_RiskActions_PositionGuid_LegacyId",
                table: "RiskMitigationActions",
                newName: "IX_RiskMitigationActions_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_RiskActions_Guid",
                table: "RiskMitigationActions",
                newName: "IX_RiskMitigationActions_Guid");

            migrationBuilder.RenameColumn(
                name: "RelationPersVenture_Pkey",
                table: "VentureResponsibilities",
                newName: "Id");

            migrationBuilder.RenameIndex(
                name: "IX_RelationPersVenture_PositionGuid_LegacyId",
                table: "VentureResponsibilities",
                newName: "IX_VentureResponsibilities_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_RelationPersVenture_Guid",
                table: "VentureResponsibilities",
                newName: "IX_VentureResponsibilities_Guid");

            migrationBuilder.RenameColumn(
                name: "RelationPersVenture_Fkey",
                table: "VentureResponsibleUnits",
                newName: "VentureResponsibilityId");

            migrationBuilder.RenameColumn(
                name: "RelationOfficeVenture_Pkey",
                table: "VentureResponsibleUnits",
                newName: "Id");

            migrationBuilder.RenameIndex(
                name: "IX_RelationOfficeVenture_PositionGuid_RelationPersVenture_Fkey",
                table: "VentureResponsibleUnits",
                newName: "IX_VentureResponsibleUnits_PositionGuid_VentureResponsibilityId");

            migrationBuilder.RenameIndex(
                name: "IX_RelationOfficeVenture_PositionGuid_LegacyId",
                table: "VentureResponsibleUnits",
                newName: "IX_VentureResponsibleUnits_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_RelationOfficeVenture_Guid",
                table: "VentureResponsibleUnits",
                newName: "IX_VentureResponsibleUnits_Guid");

            migrationBuilder.RenameColumn(
                name: "ParameterFeatureEffectsId",
                table: "EnvironmentalMeasurements",
                newName: "EnvironmentalParameterId");

            migrationBuilder.RenameColumn(
                name: "ParameterFeatureEffectsGuid",
                table: "EnvironmentalMeasurements",
                newName: "EnvironmentalParameterGuid");

            migrationBuilder.RenameColumn(
                name: "EnvFeatureAndEffectsDtlId",
                table: "EnvironmentalMeasurements",
                newName: "EnvironmentalAssessmentDetailId");

            migrationBuilder.RenameIndex(
                name: "IX_QFeatureEffects_PositionGuid_ParameterFeatureEffectsId",
                table: "EnvironmentalMeasurements",
                newName: "IX_EnvironmentalMeasurements_PositionGuid_EnvironmentalParameterId");

            migrationBuilder.RenameIndex(
                name: "IX_QFeatureEffects_PositionGuid_LegacyId",
                table: "EnvironmentalMeasurements",
                newName: "IX_EnvironmentalMeasurements_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_QFeatureEffects_PositionGuid_EnvFeatureAndEffectsDtlId",
                table: "EnvironmentalMeasurements",
                newName: "IX_EnvironmentalMeasurements_PositionGuid_EnvironmentalAssessmentDetailId");

            migrationBuilder.RenameIndex(
                name: "IX_QFeatureEffects_Guid",
                table: "EnvironmentalMeasurements",
                newName: "IX_EnvironmentalMeasurements_Guid");

            migrationBuilder.RenameColumn(
                name: "TblForms_Fkey",
                table: "ProcessPeriods",
                newName: "FormDefinitionId");

            migrationBuilder.RenameColumn(
                name: "ProcessDorehHdr_Desc",
                table: "ProcessPeriods",
                newName: "Description");

            migrationBuilder.RenameColumn(
                name: "ProcessDorehHdr_Pkey",
                table: "ProcessPeriods",
                newName: "Id");

            migrationBuilder.RenameIndex(
                name: "IX_ProcessDorehHdr_PositionGuid_TblForms_Fkey",
                table: "ProcessPeriods",
                newName: "IX_ProcessPeriods_PositionGuid_FormDefinitionId");

            migrationBuilder.RenameIndex(
                name: "IX_ProcessDorehHdr_PositionGuid_LegacyId",
                table: "ProcessPeriods",
                newName: "IX_ProcessPeriods_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_ProcessDorehHdr_Guid",
                table: "ProcessPeriods",
                newName: "IX_ProcessPeriods_Guid");

            migrationBuilder.RenameIndex(
                name: "IX_Probability_PositionGuid_LegacyId",
                table: "Probabilities",
                newName: "IX_Probabilities_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_Probability_PositionGuid_Abbreviation",
                table: "Probabilities",
                newName: "IX_Probabilities_PositionGuid_Abbreviation");

            migrationBuilder.RenameIndex(
                name: "IX_Probability_Guid",
                table: "Probabilities",
                newName: "IX_Probabilities_Guid");

            migrationBuilder.RenameIndex(
                name: "IX_ParameterFeatureEffects_PositionGuid_LegacyId",
                table: "EnvironmentalParameters",
                newName: "IX_EnvironmentalParameters_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_ParameterFeatureEffects_Guid",
                table: "EnvironmentalParameters",
                newName: "IX_EnvironmentalParameters_Guid");

            migrationBuilder.RenameColumn(
                name: "PeriodDesc",
                table: "JobHazardPeriods",
                newName: "PeriodDescription");

            migrationBuilder.RenameColumn(
                name: "JobHazardsPeriodId",
                table: "JobHazardPeriods",
                newName: "JobHazardPeriodId");

            migrationBuilder.RenameColumn(
                name: "IsDisplay",
                table: "JobHazardPeriods",
                newName: "IsVisible");

            migrationBuilder.RenameIndex(
                name: "IX_JobHazardsPeriod_PositionGuid_LegacyId",
                table: "JobHazardPeriods",
                newName: "IX_JobHazardPeriods_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_JobHazardsPeriod_Guid",
                table: "JobHazardPeriods",
                newName: "IX_JobHazardPeriods_Guid");

            migrationBuilder.RenameColumn(
                name: "TypeSend",
                table: "JobHazards",
                newName: "SendType");

            migrationBuilder.RenameColumn(
                name: "ProcessDorehHdrId",
                table: "JobHazards",
                newName: "ProcessPeriodId");

            migrationBuilder.RenameColumn(
                name: "JobHazardsPeriodId",
                table: "JobHazards",
                newName: "JobHazardPeriodId");

            migrationBuilder.RenameColumn(
                name: "HazarsTypeId",
                table: "JobHazards",
                newName: "HazardTypeId");

            migrationBuilder.RenameColumn(
                name: "FlwProcBoxId",
                table: "JobHazards",
                newName: "ProcessStepId");

            migrationBuilder.RenameIndex(
                name: "IX_JobHazardsHdr_PositionGuid_ProcessDorehHdrId",
                table: "JobHazards",
                newName: "IX_JobHazards_PositionGuid_ProcessPeriodId");

            migrationBuilder.RenameIndex(
                name: "IX_JobHazardsHdr_PositionGuid_LegacyId",
                table: "JobHazards",
                newName: "IX_JobHazards_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_JobHazardsHdr_PositionGuid_JobHazardsPeriodId",
                table: "JobHazards",
                newName: "IX_JobHazards_PositionGuid_JobHazardPeriodId");

            migrationBuilder.RenameIndex(
                name: "IX_JobHazardsHdr_PositionGuid_HazarsTypeId",
                table: "JobHazards",
                newName: "IX_JobHazards_PositionGuid_HazardTypeId");

            migrationBuilder.RenameIndex(
                name: "IX_JobHazardsHdr_PositionGuid_FlwProcBoxId",
                table: "JobHazards",
                newName: "IX_JobHazards_PositionGuid_ProcessStepId");

            migrationBuilder.RenameIndex(
                name: "IX_JobHazardsHdr_Guid",
                table: "JobHazards",
                newName: "IX_JobHazards_Guid");

            migrationBuilder.RenameColumn(
                name: "TypeSend",
                table: "JobHazardAnalyses",
                newName: "SendType");

            migrationBuilder.RenameColumn(
                name: "TblProbabilityId",
                table: "JobHazardAnalyses",
                newName: "VentureProbabilityId");

            migrationBuilder.RenameColumn(
                name: "JobHazardsPeriodId",
                table: "JobHazardAnalyses",
                newName: "JobHazardPeriodId");

            migrationBuilder.RenameColumn(
                name: "JobHazardsHdrId",
                table: "JobHazardAnalyses",
                newName: "JobHazardId");

            migrationBuilder.RenameIndex(
                name: "IX_JobHazardsAnalize_PositionGuid_TblProbabilityId",
                table: "JobHazardAnalyses",
                newName: "IX_JobHazardAnalyses_PositionGuid_VentureProbabilityId");

            migrationBuilder.RenameIndex(
                name: "IX_JobHazardsAnalize_PositionGuid_LegacyId",
                table: "JobHazardAnalyses",
                newName: "IX_JobHazardAnalyses_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_JobHazardsAnalize_PositionGuid_JobHazardsPeriodId",
                table: "JobHazardAnalyses",
                newName: "IX_JobHazardAnalyses_PositionGuid_JobHazardPeriodId");

            migrationBuilder.RenameIndex(
                name: "IX_JobHazardsAnalize_PositionGuid_JobHazardsHdrId",
                table: "JobHazardAnalyses",
                newName: "IX_JobHazardAnalyses_PositionGuid_JobHazardId");

            migrationBuilder.RenameIndex(
                name: "IX_JobHazardsAnalize_PositionGuid_IntensityId",
                table: "JobHazardAnalyses",
                newName: "IX_JobHazardAnalyses_PositionGuid_IntensityId");

            migrationBuilder.RenameIndex(
                name: "IX_JobHazardsAnalize_Guid",
                table: "JobHazardAnalyses",
                newName: "IX_JobHazardAnalyses_Guid");

            migrationBuilder.RenameColumn(
                name: "JobHazardsHdrId",
                table: "JobHazardFactors",
                newName: "JobHazardId");

            migrationBuilder.RenameIndex(
                name: "IX_JobHazardsAgent_PositionGuid_LegacyId",
                table: "JobHazardFactors",
                newName: "IX_JobHazardFactors_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_JobHazardsAgent_PositionGuid_JobHazardsHdrId",
                table: "JobHazardFactors",
                newName: "IX_JobHazardFactors_PositionGuid_JobHazardId");

            migrationBuilder.RenameIndex(
                name: "IX_JobHazardsAgent_Guid",
                table: "JobHazardFactors",
                newName: "IX_JobHazardFactors_Guid");

            migrationBuilder.RenameColumn(
                name: "VentureColumnNameId",
                table: "Intensities",
                newName: "VentureColumnId");

            migrationBuilder.RenameColumn(
                name: "Intensity_Pkey",
                table: "Intensities",
                newName: "Id");

            migrationBuilder.RenameIndex(
                name: "IX_Intensity_PositionGuid_VentureColumnNameId",
                table: "Intensities",
                newName: "IX_Intensities_PositionGuid_VentureColumnId");

            migrationBuilder.RenameIndex(
                name: "IX_Intensity_PositionGuid_LegacyId",
                table: "Intensities",
                newName: "IX_Intensities_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_Intensity_Guid",
                table: "Intensities",
                newName: "IX_Intensities_Guid");

            migrationBuilder.RenameColumn(
                name: "Impact_Desc",
                table: "Impacts",
                newName: "Description");

            migrationBuilder.RenameColumn(
                name: "Impact_Pkey",
                table: "Impacts",
                newName: "Id");

            migrationBuilder.RenameIndex(
                name: "IX_Impact_PositionGuid_LegacyId",
                table: "Impacts",
                newName: "IX_Impacts_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_Impact_Guid",
                table: "Impacts",
                newName: "IX_Impacts_Guid");

            migrationBuilder.RenameColumn(
                name: "ImediacyNo",
                table: "Urgencies",
                newName: "UrgencyNumber");

            migrationBuilder.RenameColumn(
                name: "ImediacyDesc",
                table: "Urgencies",
                newName: "UrgencyDescription");

            migrationBuilder.RenameColumn(
                name: "Imediacy_Pkey",
                table: "Urgencies",
                newName: "Id");

            migrationBuilder.RenameIndex(
                name: "IX_Imediacy_PositionGuid_LegacyId",
                table: "Urgencies",
                newName: "IX_Urgencies_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_Imediacy_Guid",
                table: "Urgencies",
                newName: "IX_Urgencies_Guid");

            migrationBuilder.RenameColumn(
                name: "RiskTypeInside_ListRoykardFkey",
                table: "RiskIdentifications",
                newName: "InternalRiskApproachIds");

            migrationBuilder.RenameColumn(
                name: "RiskTypeInside_ListFkey",
                table: "RiskIdentifications",
                newName: "InternalRiskTypeIds");

            migrationBuilder.RenameColumn(
                name: "RiskTypeInside_Fkey",
                table: "RiskIdentifications",
                newName: "InternalRiskTypeId");

            migrationBuilder.RenameColumn(
                name: "RiskHdr_Fkey",
                table: "RiskIdentifications",
                newName: "RiskHeaderId");

            migrationBuilder.RenameColumn(
                name: "RiskDtl_Fkey",
                table: "RiskIdentifications",
                newName: "RiskDetailId");

            migrationBuilder.RenameColumn(
                name: "IdentityHdr_TimeRisk",
                table: "RiskIdentifications",
                newName: "TimeRisk");

            migrationBuilder.RenameColumn(
                name: "IdentityHdr_LocationType",
                table: "RiskIdentifications",
                newName: "LocationType");

            migrationBuilder.RenameColumn(
                name: "IdentityHdr_Identity",
                table: "RiskIdentifications",
                newName: "Identity");

            migrationBuilder.RenameColumn(
                name: "IdentityHdr_Date",
                table: "RiskIdentifications",
                newName: "Date");

            migrationBuilder.RenameColumn(
                name: "IdentityHdr_Comment",
                table: "RiskIdentifications",
                newName: "Comment");

            migrationBuilder.RenameColumn(
                name: "IdentityHdr_Pkey",
                table: "RiskIdentifications",
                newName: "Id");

            migrationBuilder.RenameIndex(
                name: "IX_IdentityHdr_PositionGuid_RiskTypeInside_Fkey",
                table: "RiskIdentifications",
                newName: "IX_RiskIdentifications_PositionGuid_InternalRiskTypeId");

            migrationBuilder.RenameIndex(
                name: "IX_IdentityHdr_PositionGuid_RiskHdr_Fkey",
                table: "RiskIdentifications",
                newName: "IX_RiskIdentifications_PositionGuid_RiskHeaderId");

            migrationBuilder.RenameIndex(
                name: "IX_IdentityHdr_PositionGuid_RiskDtl_Fkey",
                table: "RiskIdentifications",
                newName: "IX_RiskIdentifications_PositionGuid_RiskDetailId");

            migrationBuilder.RenameIndex(
                name: "IX_IdentityHdr_PositionGuid_LegacyId",
                table: "RiskIdentifications",
                newName: "IX_RiskIdentifications_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_IdentityHdr_Guid",
                table: "RiskIdentifications",
                newName: "IX_RiskIdentifications_Guid");

            migrationBuilder.RenameColumn(
                name: "IdentityHdr_Fkey",
                table: "IdentificationManagementComments",
                newName: "RiskIdentificationId");

            migrationBuilder.RenameColumn(
                name: "IdentityComManage_Desc",
                table: "IdentificationManagementComments",
                newName: "Description");

            migrationBuilder.RenameColumn(
                name: "IdentityComManage_Pkey",
                table: "IdentificationManagementComments",
                newName: "Id");

            migrationBuilder.RenameIndex(
                name: "IX_IdentityComManage_PositionGuid_LegacyId",
                table: "IdentificationManagementComments",
                newName: "IX_IdentificationManagementComments_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_IdentityComManage_PositionGuid_IdentityHdr_Fkey",
                table: "IdentificationManagementComments",
                newName: "IX_IdentificationManagementComments_PositionGuid_RiskIdentificationId");

            migrationBuilder.RenameIndex(
                name: "IX_IdentityComManage_Guid",
                table: "IdentificationManagementComments",
                newName: "IX_IdentificationManagementComments_Guid");

            migrationBuilder.RenameColumn(
                name: "IdentityHdr_Fkey",
                table: "IdentificationControlComments",
                newName: "RiskIdentificationId");

            migrationBuilder.RenameColumn(
                name: "IdentityComControl_Desc",
                table: "IdentificationControlComments",
                newName: "Description");

            migrationBuilder.RenameColumn(
                name: "IdentityComControl_Pkey",
                table: "IdentificationControlComments",
                newName: "Id");

            migrationBuilder.RenameIndex(
                name: "IX_IdentityComControl_PositionGuid_LegacyId",
                table: "IdentificationControlComments",
                newName: "IX_IdentificationControlComments_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_IdentityComControl_PositionGuid_IdentityHdr_Fkey",
                table: "IdentificationControlComments",
                newName: "IX_IdentificationControlComments_PositionGuid_RiskIdentificationId");

            migrationBuilder.RenameIndex(
                name: "IX_IdentityComControl_Guid",
                table: "IdentificationControlComments",
                newName: "IX_IdentificationControlComments_Guid");

            migrationBuilder.RenameColumn(
                name: "HdrStructure_Seprator",
                table: "ImportLayouts",
                newName: "Separator");

            migrationBuilder.RenameColumn(
                name: "HdrStructure_FileType",
                table: "ImportLayouts",
                newName: "FileType");

            migrationBuilder.RenameColumn(
                name: "HdrStructure_Desc",
                table: "ImportLayouts",
                newName: "Description");

            migrationBuilder.RenameColumn(
                name: "HdrStructure_Pkey",
                table: "ImportLayouts",
                newName: "Id");

            migrationBuilder.RenameIndex(
                name: "IX_HdrStructure_PositionGuid_LegacyId",
                table: "ImportLayouts",
                newName: "IX_ImportLayouts_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_HdrStructure_Guid",
                table: "ImportLayouts",
                newName: "IX_ImportLayouts_Guid");

            migrationBuilder.RenameIndex(
                name: "IX_HazarsType_PositionGuid_LegacyId",
                table: "HazardTypes",
                newName: "IX_HazardTypes_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_HazarsType_Guid",
                table: "HazardTypes",
                newName: "IX_HazardTypes_Guid");

            migrationBuilder.RenameColumn(
                name: "Probability_Fkey",
                table: "RiskGrades",
                newName: "ProbabilityId");

            migrationBuilder.RenameColumn(
                name: "ForceRisk_Fkey",
                table: "RiskGrades",
                newName: "RiskSeverityId");

            migrationBuilder.RenameColumn(
                name: "Consequence_Fkey",
                table: "RiskGrades",
                newName: "ConsequenceId");

            migrationBuilder.RenameColumn(
                name: "GradeRisk_Pkey",
                table: "RiskGrades",
                newName: "Id");

            migrationBuilder.RenameIndex(
                name: "IX_GradeRisk_PositionGuid_LegacyId",
                table: "RiskGrades",
                newName: "IX_RiskGrades_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_GradeRisk_PositionGuid_ForceRisk_Fkey",
                table: "RiskGrades",
                newName: "IX_RiskGrades_PositionGuid_RiskSeverityId");

            migrationBuilder.RenameIndex(
                name: "IX_GradeRisk_PositionGuid_Consequence_Fkey",
                table: "RiskGrades",
                newName: "IX_RiskGrades_PositionGuid_ConsequenceId");

            migrationBuilder.RenameIndex(
                name: "IX_GradeRisk_Guid",
                table: "RiskGrades",
                newName: "IX_RiskGrades_Guid");

            migrationBuilder.RenameColumn(
                name: "ForceRisk_IsFormIdentity",
                table: "RiskSeverities",
                newName: "IsFormIdentity");

            migrationBuilder.RenameColumn(
                name: "ForceRisk_Desc",
                table: "RiskSeverities",
                newName: "Description");

            migrationBuilder.RenameColumn(
                name: "ForceRisk_Abbreviation",
                table: "RiskSeverities",
                newName: "Abbreviation");

            migrationBuilder.RenameColumn(
                name: "Approach_Fkey",
                table: "RiskSeverities",
                newName: "ApproachId");

            migrationBuilder.RenameColumn(
                name: "ForceRisk_Pkey",
                table: "RiskSeverities",
                newName: "Id");

            migrationBuilder.RenameIndex(
                name: "IX_ForceRisk_PositionGuid_LegacyId",
                table: "RiskSeverities",
                newName: "IX_RiskSeverities_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_ForceRisk_PositionGuid_Approach_Fkey",
                table: "RiskSeverities",
                newName: "IX_RiskSeverities_PositionGuid_ApproachId");

            migrationBuilder.RenameIndex(
                name: "IX_ForceRisk_Guid",
                table: "RiskSeverities",
                newName: "IX_RiskSeverities_Guid");

            migrationBuilder.RenameColumn(
                name: "FlwProcessBox_Desc2",
                table: "ProcessSteps",
                newName: "SecondDescription");

            migrationBuilder.RenameColumn(
                name: "FlwProcessBox_Desc1",
                table: "ProcessSteps",
                newName: "FirstDescription");

            migrationBuilder.RenameColumn(
                name: "FlwProcessBox_Pkey",
                table: "ProcessSteps",
                newName: "Id");

            migrationBuilder.RenameIndex(
                name: "IX_FlwProcessBox_PositionGuid_LegacyId",
                table: "ProcessSteps",
                newName: "IX_ProcessSteps_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_FlwProcessBox_Guid",
                table: "ProcessSteps",
                newName: "IX_ProcessSteps_Guid");

            migrationBuilder.RenameColumn(
                name: "EnvTemplateOffice_Ptype",
                table: "EnvironmentalTemplateUnits",
                newName: "ProcessType");

            migrationBuilder.RenameColumn(
                name: "EnvTemplateOffice_Pkey",
                table: "EnvironmentalTemplateUnits",
                newName: "Id");

            migrationBuilder.RenameIndex(
                name: "IX_EnvTemplateOffice_PositionGuid_LegacyId",
                table: "EnvironmentalTemplateUnits",
                newName: "IX_EnvironmentalTemplateUnits_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_EnvTemplateOffice_Guid",
                table: "EnvironmentalTemplateUnits",
                newName: "IX_EnvironmentalTemplateUnits_Guid");

            migrationBuilder.RenameColumn(
                name: "Table_Fkey",
                table: "EnvironmentalTemplateAspects",
                newName: "TableId");

            migrationBuilder.RenameColumn(
                name: "EnvTemplateFeature_pType",
                table: "EnvironmentalTemplateAspects",
                newName: "ProcessType");

            migrationBuilder.RenameColumn(
                name: "EnvTemplateActivity_Fkey",
                table: "EnvironmentalTemplateAspects",
                newName: "EnvironmentalTemplateActivityId");

            migrationBuilder.RenameColumn(
                name: "EnvTemplateFeature_Pkey",
                table: "EnvironmentalTemplateAspects",
                newName: "Id");

            migrationBuilder.RenameIndex(
                name: "IX_EnvTemplateFeature_PositionGuid_LegacyId",
                table: "EnvironmentalTemplateAspects",
                newName: "IX_EnvironmentalTemplateAspects_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_EnvTemplateFeature_PositionGuid_EnvTemplateActivity_Fkey",
                table: "EnvironmentalTemplateAspects",
                newName: "IX_EnvironmentalTemplateAspects_PositionGuid_EnvironmentalTemplateActivityId");

            migrationBuilder.RenameIndex(
                name: "IX_EnvTemplateFeature_Guid",
                table: "EnvironmentalTemplateAspects",
                newName: "IX_EnvironmentalTemplateAspects_Guid");

            migrationBuilder.RenameColumn(
                name: "EnvTemplateOffice_Fkey",
                table: "EnvironmentalTemplateActivities",
                newName: "EnvironmentalTemplateUnitId");

            migrationBuilder.RenameColumn(
                name: "EnvActivity_Fkey",
                table: "EnvironmentalTemplateActivities",
                newName: "EnvironmentalActivityId");

            migrationBuilder.RenameColumn(
                name: "EnvTemplateActivity_Pkey",
                table: "EnvironmentalTemplateActivities",
                newName: "Id");

            migrationBuilder.RenameIndex(
                name: "IX_EnvTemplateActivity_PositionGuid_LegacyId",
                table: "EnvironmentalTemplateActivities",
                newName: "IX_EnvironmentalTemplateActivities_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_EnvTemplateActivity_PositionGuid_EnvTemplateOffice_Fkey",
                table: "EnvironmentalTemplateActivities",
                newName: "IX_EnvironmentalTemplateActivities_PositionGuid_EnvironmentalTemplateUnitId");

            migrationBuilder.RenameIndex(
                name: "IX_EnvTemplateActivity_PositionGuid_EnvActivity_Fkey",
                table: "EnvironmentalTemplateActivities",
                newName: "IX_EnvironmentalTemplateActivities_PositionGuid_EnvironmentalActivityId");

            migrationBuilder.RenameIndex(
                name: "IX_EnvTemplateActivity_Guid",
                table: "EnvironmentalTemplateActivities",
                newName: "IX_EnvironmentalTemplateActivities_Guid");

            migrationBuilder.RenameColumn(
                name: "EnvFeatureDefault_Value",
                table: "EnvironmentalAspectDefaults",
                newName: "Value");

            migrationBuilder.RenameColumn(
                name: "EnvFeatureDefault_StartDate",
                table: "EnvironmentalAspectDefaults",
                newName: "StartDate");

            migrationBuilder.RenameColumn(
                name: "EnvFeatureDefault_Series",
                table: "EnvironmentalAspectDefaults",
                newName: "Series");

            migrationBuilder.RenameColumn(
                name: "EnvFeatureDefault_EndDate",
                table: "EnvironmentalAspectDefaults",
                newName: "EndDate");

            migrationBuilder.RenameColumn(
                name: "EnvFeatureDefault_Pkey",
                table: "EnvironmentalAspectDefaults",
                newName: "Id");

            migrationBuilder.RenameIndex(
                name: "IX_EnvFeatureDefault_PositionGuid_LegacyId",
                table: "EnvironmentalAspectDefaults",
                newName: "IX_EnvironmentalAspectDefaults_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_EnvFeatureDefault_Guid",
                table: "EnvironmentalAspectDefaults",
                newName: "IX_EnvironmentalAspectDefaults_Guid");

            migrationBuilder.RenameColumn(
                name: "TypeSend",
                table: "EnvironmentalAssessments",
                newName: "SendType");

            migrationBuilder.RenameColumn(
                name: "ProcessLevel_Fkey",
                table: "EnvironmentalAssessments",
                newName: "ProcessLevelId");

            migrationBuilder.RenameColumn(
                name: "EnvFeatureAndEffectsHdr_Year",
                table: "EnvironmentalAssessments",
                newName: "Year");

            migrationBuilder.RenameColumn(
                name: "EnvFeatureAndEffectsHdr_Ptype",
                table: "EnvironmentalAssessments",
                newName: "ProcessType");

            migrationBuilder.RenameColumn(
                name: "EnvFeatureAndEffectsHdr_Date",
                table: "EnvironmentalAssessments",
                newName: "Date");

            migrationBuilder.RenameColumn(
                name: "EnvFeatureAndEffectsHdr_Pkey",
                table: "EnvironmentalAssessments",
                newName: "Id");

            migrationBuilder.RenameIndex(
                name: "IX_EnvFeatureAndEffectsHdr_PositionGuid_LegacyId",
                table: "EnvironmentalAssessments",
                newName: "IX_EnvironmentalAssessments_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_EnvFeatureAndEffectsHdr_Guid",
                table: "EnvironmentalAssessments",
                newName: "IX_EnvironmentalAssessments_Guid");

            migrationBuilder.RenameColumn(
                name: "WastOfReqId",
                table: "EnvironmentalAssessmentDetails",
                newName: "ResourceWasteId");

            migrationBuilder.RenameColumn(
                name: "TaxicId",
                table: "EnvironmentalAssessmentDetails",
                newName: "ToxicityId");

            migrationBuilder.RenameColumn(
                name: "S_Tahlil",
                table: "EnvironmentalAssessmentDetails",
                newName: "ResourceWasteScore");

            migrationBuilder.RenameColumn(
                name: "S_Sami",
                table: "EnvironmentalAssessmentDetails",
                newName: "ToxicityScore");

            migrationBuilder.RenameColumn(
                name: "S_Hasasiat",
                table: "EnvironmentalAssessmentDetails",
                newName: "SensitivityScore");

            migrationBuilder.RenameColumn(
                name: "S_Fiziki",
                table: "EnvironmentalAssessmentDetails",
                newName: "PhysicalScore");

            migrationBuilder.RenameColumn(
                name: "S_Enteshar",
                table: "EnvironmentalAssessmentDetails",
                newName: "DischargeScore");

            migrationBuilder.RenameColumn(
                name: "S_Elzamat",
                table: "EnvironmentalAssessmentDetails",
                newName: "LegalRequirementScore");

            migrationBuilder.RenameColumn(
                name: "S_Degree",
                table: "EnvironmentalAssessmentDetails",
                newName: "DegreeScore");

            migrationBuilder.RenameColumn(
                name: "S_Control",
                table: "EnvironmentalAssessmentDetails",
                newName: "ControlScore");

            migrationBuilder.RenameColumn(
                name: "S_Arzyabi",
                table: "EnvironmentalAssessmentDetails",
                newName: "LifeCycleScore");

            migrationBuilder.RenameColumn(
                name: "Q_Qty",
                table: "EnvironmentalAssessmentDetails",
                newName: "Quantity");

            migrationBuilder.RenameColumn(
                name: "ProbabiliddadId",
                table: "EnvironmentalAssessmentDetails",
                newName: "ProbabilityId");

            migrationBuilder.RenameColumn(
                name: "PhsicalId",
                table: "EnvironmentalAssessmentDetails",
                newName: "PhysicalId");

            migrationBuilder.RenameColumn(
                name: "P_EhtemalVo",
                table: "EnvironmentalAssessmentDetails",
                newName: "ProbabilityScore");

            migrationBuilder.RenameColumn(
                name: "LegalreqId",
                table: "EnvironmentalAssessmentDetails",
                newName: "LegalRequirementId");

            migrationBuilder.RenameColumn(
                name: "IsnotNormal",
                table: "EnvironmentalAssessmentDetails",
                newName: "IsAbnormal");

            migrationBuilder.RenameColumn(
                name: "EnvFeatureAndEffectsHdr_Fkey",
                table: "EnvironmentalAssessmentDetails",
                newName: "EnvironmentalAssessmentId");

            migrationBuilder.RenameColumn(
                name: "EnvActivity_Fkey",
                table: "EnvironmentalAssessmentDetails",
                newName: "EnvironmentalActivityId");

            migrationBuilder.RenameColumn(
                name: "D_Ashkar",
                table: "EnvironmentalAssessmentDetails",
                newName: "DetectionScore");

            migrationBuilder.RenameColumn(
                name: "CF_ZaribControl",
                table: "EnvironmentalAssessmentDetails",
                newName: "ControlCoefficient");

            migrationBuilder.RenameColumn(
                name: "EnvFeatureAndEffectsDtl_Pkey",
                table: "EnvironmentalAssessmentDetails",
                newName: "Id");

            migrationBuilder.RenameIndex(
                name: "IX_EnvFeatureAndEffectsDtl_PositionGuid_LegacyId",
                table: "EnvironmentalAssessmentDetails",
                newName: "IX_EnvironmentalAssessmentDetails_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_EnvFeatureAndEffectsDtl_PositionGuid_EnvFeatureAndEffectsHdr_Fkey",
                table: "EnvironmentalAssessmentDetails",
                newName: "IX_EnvironmentalAssessmentDetails_PositionGuid_EnvironmentalAssessmentId");

            migrationBuilder.RenameIndex(
                name: "IX_EnvFeatureAndEffectsDtl_PositionGuid_EnvActivity_Fkey",
                table: "EnvironmentalAssessmentDetails",
                newName: "IX_EnvironmentalAssessmentDetails_PositionGuid_EnvironmentalActivityId");

            migrationBuilder.RenameIndex(
                name: "IX_EnvFeatureAndEffectsDtl_Guid",
                table: "EnvironmentalAssessmentDetails",
                newName: "IX_EnvironmentalAssessmentDetails_Guid");

            migrationBuilder.RenameColumn(
                name: "EnvFeature_PType",
                table: "EnvironmentalAspects",
                newName: "ProcessType");

            migrationBuilder.RenameColumn(
                name: "EnvFeature_Desc",
                table: "EnvironmentalAspects",
                newName: "Description");

            migrationBuilder.RenameColumn(
                name: "EnvFeature_Pkey",
                table: "EnvironmentalAspects",
                newName: "Id");

            migrationBuilder.RenameIndex(
                name: "IX_EnvFeature_PositionGuid_LegacyId",
                table: "EnvironmentalAspects",
                newName: "IX_EnvironmentalAspects_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_EnvFeature_Guid",
                table: "EnvironmentalAspects",
                newName: "IX_EnvironmentalAspects_Guid");

            migrationBuilder.RenameColumn(
                name: "TableValue_Fkey",
                table: "EnvironmentalEffectLinks",
                newName: "TableValueId");

            migrationBuilder.RenameColumn(
                name: "EnvFeatureAndEffectsDtl_Fkey",
                table: "EnvironmentalEffectLinks",
                newName: "EnvironmentalAssessmentDetailId");

            migrationBuilder.RenameColumn(
                name: "EnvEffectsList_Type",
                table: "EnvironmentalEffectLinks",
                newName: "Type");

            migrationBuilder.RenameColumn(
                name: "EnvEffectsList_Pkey",
                table: "EnvironmentalEffectLinks",
                newName: "Id");

            migrationBuilder.RenameIndex(
                name: "IX_EnvEffectsList_PositionGuid_LegacyId",
                table: "EnvironmentalEffectLinks",
                newName: "IX_EnvironmentalEffectLinks_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_EnvEffectsList_PositionGuid_EnvFeatureAndEffectsDtl_Fkey",
                table: "EnvironmentalEffectLinks",
                newName: "IX_EnvironmentalEffectLinks_PositionGuid_EnvironmentalAssessmentDetailId");

            migrationBuilder.RenameIndex(
                name: "IX_EnvEffectsList_Guid",
                table: "EnvironmentalEffectLinks",
                newName: "IX_EnvironmentalEffectLinks_Guid");

            migrationBuilder.RenameColumn(
                name: "EnvEffects_Ptype",
                table: "EnvironmentalEffects",
                newName: "ProcessType");

            migrationBuilder.RenameColumn(
                name: "EnvEffects_Desc",
                table: "EnvironmentalEffects",
                newName: "Description");

            migrationBuilder.RenameColumn(
                name: "EnvEffects_Pkey",
                table: "EnvironmentalEffects",
                newName: "Id");

            migrationBuilder.RenameIndex(
                name: "IX_EnvEffects_PositionGuid_LegacyId",
                table: "EnvironmentalEffects",
                newName: "IX_EnvironmentalEffects_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_EnvEffects_Guid",
                table: "EnvironmentalEffects",
                newName: "IX_EnvironmentalEffects_Guid");

            migrationBuilder.RenameColumn(
                name: "EnvActivity_Ptype",
                table: "EnvironmentalActivities",
                newName: "ProcessType");

            migrationBuilder.RenameColumn(
                name: "EnvActivity_Exception",
                table: "EnvironmentalActivities",
                newName: "Exception");

            migrationBuilder.RenameColumn(
                name: "EnvActivity_Desc",
                table: "EnvironmentalActivities",
                newName: "Description");

            migrationBuilder.RenameColumn(
                name: "EnvActivity_Pkey",
                table: "EnvironmentalActivities",
                newName: "Id");

            migrationBuilder.RenameIndex(
                name: "IX_EnvActivity_PositionGuid_LegacyId",
                table: "EnvironmentalActivities",
                newName: "IX_EnvironmentalActivities_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_EnvActivity_Guid",
                table: "EnvironmentalActivities",
                newName: "IX_EnvironmentalActivities_Guid");

            migrationBuilder.RenameColumn(
                name: "DuranceNo",
                table: "Durations",
                newName: "DurationNumber");

            migrationBuilder.RenameColumn(
                name: "DuranceDesc",
                table: "Durations",
                newName: "DurationDescription");

            migrationBuilder.RenameColumn(
                name: "Durance_Pkey",
                table: "Durations",
                newName: "Id");

            migrationBuilder.RenameIndex(
                name: "IX_Durance_PositionGuid_LegacyId",
                table: "Durations",
                newName: "IX_Durations_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_Durance_Guid",
                table: "Durations",
                newName: "IX_Durations_Guid");

            migrationBuilder.RenameColumn(
                name: "HdrStructure_Fkey",
                table: "ImportFields",
                newName: "ImportLayoutId");

            migrationBuilder.RenameColumn(
                name: "DtlStructure_StartIndex",
                table: "ImportFields",
                newName: "StartIndex");

            migrationBuilder.RenameColumn(
                name: "DtlStructure_Radif",
                table: "ImportFields",
                newName: "RowNumber");

            migrationBuilder.RenameColumn(
                name: "DtlStructure_LName",
                table: "ImportFields",
                newName: "LName");

            migrationBuilder.RenameColumn(
                name: "DtlStructure_FldType",
                table: "ImportFields",
                newName: "FieldType");

            migrationBuilder.RenameColumn(
                name: "DtlStructure_FName",
                table: "ImportFields",
                newName: "FName");

            migrationBuilder.RenameColumn(
                name: "DtlStructure_ColNo",
                table: "ImportFields",
                newName: "ColumnNumber");

            migrationBuilder.RenameColumn(
                name: "DtlStructure_CharCount",
                table: "ImportFields",
                newName: "CharacterCount");

            migrationBuilder.RenameColumn(
                name: "DtlStructure_Pkey",
                table: "ImportFields",
                newName: "Id");

            migrationBuilder.RenameIndex(
                name: "IX_DtlStructure_PositionGuid_LegacyId",
                table: "ImportFields",
                newName: "IX_ImportFields_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_DtlStructure_PositionGuid_HdrStructure_Fkey",
                table: "ImportFields",
                newName: "IX_ImportFields_PositionGuid_ImportLayoutId");

            migrationBuilder.RenameIndex(
                name: "IX_DtlStructure_Guid",
                table: "ImportFields",
                newName: "IX_ImportFields_Guid");

            migrationBuilder.RenameColumn(
                name: "DominoAffectId",
                table: "DominoEffects",
                newName: "Id");

            migrationBuilder.RenameIndex(
                name: "IX_DominoAffect_PositionGuid_LegacyId",
                table: "DominoEffects",
                newName: "IX_DominoEffects_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_DominoAffect_Guid",
                table: "DominoEffects",
                newName: "IX_DominoEffects_Guid");

            migrationBuilder.RenameColumn(
                name: "RiskHdr_Fkey",
                table: "ControlHeaders",
                newName: "RiskHeaderId");

            migrationBuilder.RenameColumn(
                name: "RiskDtl_Fkey",
                table: "ControlHeaders",
                newName: "RiskDetailId");

            migrationBuilder.RenameColumn(
                name: "Project_Fkey",
                table: "ControlHeaders",
                newName: "ProjectId");

            migrationBuilder.RenameColumn(
                name: "ProcessDorehHdr_Fkey",
                table: "ControlHeaders",
                newName: "ProcessPeriodId");

            migrationBuilder.RenameColumn(
                name: "FlwProcessBox_Fkey",
                table: "ControlHeaders",
                newName: "ProcessStepId");

            migrationBuilder.RenameColumn(
                name: "ControlHdr_Number",
                table: "ControlHeaders",
                newName: "Number");

            migrationBuilder.RenameColumn(
                name: "ControlHdr_Date",
                table: "ControlHeaders",
                newName: "Date");

            migrationBuilder.RenameColumn(
                name: "ControlHdr_Pkey",
                table: "ControlHeaders",
                newName: "Id");

            migrationBuilder.RenameIndex(
                name: "IX_ControlHdr_PositionGuid_RiskHdr_Fkey",
                table: "ControlHeaders",
                newName: "IX_ControlHeaders_PositionGuid_RiskHeaderId");

            migrationBuilder.RenameIndex(
                name: "IX_ControlHdr_PositionGuid_RiskDtl_Fkey",
                table: "ControlHeaders",
                newName: "IX_ControlHeaders_PositionGuid_RiskDetailId");

            migrationBuilder.RenameIndex(
                name: "IX_ControlHdr_PositionGuid_ProcessDorehHdr_Fkey",
                table: "ControlHeaders",
                newName: "IX_ControlHeaders_PositionGuid_ProcessPeriodId");

            migrationBuilder.RenameIndex(
                name: "IX_ControlHdr_PositionGuid_LegacyId",
                table: "ControlHeaders",
                newName: "IX_ControlHeaders_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_ControlHdr_PositionGuid_FlwProcessBox_Fkey",
                table: "ControlHeaders",
                newName: "IX_ControlHeaders_PositionGuid_ProcessStepId");

            migrationBuilder.RenameIndex(
                name: "IX_ControlHdr_Guid",
                table: "ControlHeaders",
                newName: "IX_ControlHeaders_Guid");

            migrationBuilder.RenameColumn(
                name: "ProjectDtl_Fkey",
                table: "ControlDetails",
                newName: "ProjectDetailId");

            migrationBuilder.RenameColumn(
                name: "ControlHdr_Fkey",
                table: "ControlDetails",
                newName: "ControlHeaderId");

            migrationBuilder.RenameColumn(
                name: "ControlDtl_StartDate",
                table: "ControlDetails",
                newName: "StartDate");

            migrationBuilder.RenameColumn(
                name: "ControlDtl_Manabe",
                table: "ControlDetails",
                newName: "Resources");

            migrationBuilder.RenameColumn(
                name: "ControlDtl_EndDate",
                table: "ControlDetails",
                newName: "EndDate");

            migrationBuilder.RenameColumn(
                name: "ControlDtl_Desc",
                table: "ControlDetails",
                newName: "Description");

            migrationBuilder.RenameColumn(
                name: "ControlDtl_Pkey",
                table: "ControlDetails",
                newName: "Id");

            migrationBuilder.RenameIndex(
                name: "IX_ControlDtl_PositionGuid_LegacyId",
                table: "ControlDetails",
                newName: "IX_ControlDetails_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_ControlDtl_PositionGuid_ControlHdr_Fkey",
                table: "ControlDetails",
                newName: "IX_ControlDetails_PositionGuid_ControlHeaderId");

            migrationBuilder.RenameIndex(
                name: "IX_ControlDtl_Guid",
                table: "ControlDetails",
                newName: "IX_ControlDetails_Guid");

            migrationBuilder.RenameIndex(
                name: "IX_Consequence_PositionGuid_Title",
                table: "Consequences",
                newName: "IX_Consequences_PositionGuid_Title");

            migrationBuilder.RenameIndex(
                name: "IX_Consequence_PositionGuid_LegacyId",
                table: "Consequences",
                newName: "IX_Consequences_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_Consequence_Guid",
                table: "Consequences",
                newName: "IX_Consequences_Guid");

            migrationBuilder.RenameColumn(
                name: "ComplexityNo",
                table: "Complexities",
                newName: "ComplexityNumber");

            migrationBuilder.RenameColumn(
                name: "ComplexityDesc",
                table: "Complexities",
                newName: "ComplexityDescription");

            migrationBuilder.RenameColumn(
                name: "Complexity_Pkey",
                table: "Complexities",
                newName: "Id");

            migrationBuilder.RenameIndex(
                name: "IX_Complexity_PositionGuid_LegacyId",
                table: "Complexities",
                newName: "IX_Complexities_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_Complexity_Guid",
                table: "Complexities",
                newName: "IX_Complexities_Guid");

            migrationBuilder.RenameColumn(
                name: "VentureColumnNameId",
                table: "Compatibilities",
                newName: "VentureColumnId");

            migrationBuilder.RenameColumn(
                name: "CompatibilityNo",
                table: "Compatibilities",
                newName: "CompatibilityNumber");

            migrationBuilder.RenameColumn(
                name: "CompatibilityDesc",
                table: "Compatibilities",
                newName: "CompatibilityDescription");

            migrationBuilder.RenameColumn(
                name: "Compatibility_Pkey",
                table: "Compatibilities",
                newName: "Id");

            migrationBuilder.RenameIndex(
                name: "IX_Compatibility_PositionGuid_VentureColumnNameId",
                table: "Compatibilities",
                newName: "IX_Compatibilities_PositionGuid_VentureColumnId");

            migrationBuilder.RenameIndex(
                name: "IX_Compatibility_PositionGuid_LegacyId",
                table: "Compatibilities",
                newName: "IX_Compatibilities_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_Compatibility_Guid",
                table: "Compatibilities",
                newName: "IX_Compatibilities_Guid");

            migrationBuilder.RenameColumn(
                name: "Approach_pType",
                table: "Approaches",
                newName: "ProcessType");

            migrationBuilder.RenameColumn(
                name: "Approach_Desc",
                table: "Approaches",
                newName: "Description");

            migrationBuilder.RenameColumn(
                name: "Approach_Pkey",
                table: "Approaches",
                newName: "Id");

            migrationBuilder.RenameIndex(
                name: "IX_Approach_PositionGuid_LegacyId",
                table: "Approaches",
                newName: "IX_Approaches_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_Approach_Guid",
                table: "Approaches",
                newName: "IX_Approaches_Guid");

            migrationBuilder.RenameColumn(
                name: "AffectDomainId",
                table: "ImpactScopes",
                newName: "Id");

            migrationBuilder.RenameIndex(
                name: "IX_AffectDomain_PositionGuid_LegacyId",
                table: "ImpactScopes",
                newName: "IX_ImpactScopes_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_AffectDomain_Guid",
                table: "ImpactScopes",
                newName: "IX_ImpactScopes_Guid");

            migrationBuilder.RenameColumn(
                name: "RiskForms_Fkey",
                table: "RiskFormPermissions",
                newName: "RiskAssessmentFormId");

            migrationBuilder.RenameColumn(
                name: "AccessRiskForms_Pkey",
                table: "RiskFormPermissions",
                newName: "Id");

            migrationBuilder.RenameIndex(
                name: "IX_AccessRiskForms_PositionGuid_LegacyId",
                table: "RiskFormPermissions",
                newName: "IX_RiskFormPermissions_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_AccessRiskForms_Guid",
                table: "RiskFormPermissions",
                newName: "IX_RiskFormPermissions_Guid");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Workflows",
                table: "Workflows",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_VentureStrategyImpacts",
                table: "VentureStrategyImpacts",
                column: "Id");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_VentureResponses_PositionGuid_Id",
                table: "VentureResponses",
                columns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_VentureResponses",
                table: "VentureResponses",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_VentureRelations",
                table: "VentureRelations",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_VenturePositiveFactors",
                table: "VenturePositiveFactors",
                column: "Id");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_VenturePeriods_PositionGuid_Id",
                table: "VenturePeriods",
                columns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_VenturePeriods",
                table: "VenturePeriods",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_VentureMerges",
                table: "VentureMerges",
                column: "Id");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_VentureControlTypes_PositionGuid_Id",
                table: "VentureControlTypes",
                columns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_VentureControlTypes",
                table: "VentureControlTypes",
                column: "Id");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_VentureControlStatuses_PositionGuid_Id",
                table: "VentureControlStatuses",
                columns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_VentureControlStatuses",
                table: "VentureControlStatuses",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_VentureControls",
                table: "VentureControls",
                column: "Id");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_VentureColumns_PositionGuid_Id",
                table: "VentureColumns",
                columns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_VentureColumns",
                table: "VentureColumns",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_VentureAnalyses",
                table: "VentureAnalyses",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_VentureAgents",
                table: "VentureAgents",
                column: "Id");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_Ventures_PositionGuid_Id",
                table: "Ventures",
                columns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_Ventures",
                table: "Ventures",
                column: "Id");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_FormDefinitions_PositionGuid_Id",
                table: "FormDefinitions",
                columns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_FormDefinitions",
                table: "FormDefinitions",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_RiskConversions",
                table: "RiskConversions",
                column: "Id");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_VentureProbabilities_PositionGuid_Id",
                table: "VentureProbabilities",
                columns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_VentureProbabilities",
                table: "VentureProbabilities",
                column: "Id");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_RiskStrategies_PositionGuid_Id",
                table: "RiskStrategies",
                columns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_RiskStrategies",
                table: "RiskStrategies",
                column: "Id");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_StrategyImpactItems_PositionGuid_Id",
                table: "StrategyImpactItems",
                columns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_StrategyImpactItems",
                table: "StrategyImpactItems",
                column: "Id");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_InternalRiskTypes_PositionGuid_Id",
                table: "InternalRiskTypes",
                columns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_InternalRiskTypes",
                table: "InternalRiskTypes",
                column: "Id");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_RiskTypes_PositionGuid_Id",
                table: "RiskTypes",
                columns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_RiskTypes",
                table: "RiskTypes",
                column: "Id");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_RiskRecords_PositionGuid_Id",
                table: "RiskRecords",
                columns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_RiskRecords",
                table: "RiskRecords",
                column: "Id");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_RiskHeaders_PositionGuid_Id",
                table: "RiskHeaders",
                columns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_RiskHeaders",
                table: "RiskHeaders",
                column: "Id");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_RiskAssessmentForms_PositionGuid_Id",
                table: "RiskAssessmentForms",
                columns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_RiskAssessmentForms",
                table: "RiskAssessmentForms",
                column: "Id");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_RiskDetails_PositionGuid_Id",
                table: "RiskDetails",
                columns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_RiskDetails",
                table: "RiskDetails",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_RiskControls",
                table: "RiskControls",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_RiskAnalysisLogs",
                table: "RiskAnalysisLogs",
                column: "Id");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_RiskAnalyses_PositionGuid_Id",
                table: "RiskAnalyses",
                columns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_RiskAnalyses",
                table: "RiskAnalyses",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_RiskMitigationActions",
                table: "RiskMitigationActions",
                column: "Id");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_VentureResponsibilities_PositionGuid_Id",
                table: "VentureResponsibilities",
                columns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_VentureResponsibilities",
                table: "VentureResponsibilities",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_VentureResponsibleUnits",
                table: "VentureResponsibleUnits",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_EnvironmentalMeasurements",
                table: "EnvironmentalMeasurements",
                column: "Id");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_ProcessPeriods_PositionGuid_Id",
                table: "ProcessPeriods",
                columns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_ProcessPeriods",
                table: "ProcessPeriods",
                column: "Id");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_Probabilities_PositionGuid_Id",
                table: "Probabilities",
                columns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_Probabilities",
                table: "Probabilities",
                column: "Id");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_EnvironmentalParameters_PositionGuid_Id",
                table: "EnvironmentalParameters",
                columns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_EnvironmentalParameters",
                table: "EnvironmentalParameters",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_OperationLogs",
                table: "OperationLogs",
                column: "Guid");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_JobHazardPeriods_PositionGuid_Id",
                table: "JobHazardPeriods",
                columns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_JobHazardPeriods",
                table: "JobHazardPeriods",
                column: "Id");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_JobHazards_PositionGuid_Id",
                table: "JobHazards",
                columns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_JobHazards",
                table: "JobHazards",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_JobHazardAnalyses",
                table: "JobHazardAnalyses",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_JobHazardFactors",
                table: "JobHazardFactors",
                column: "Id");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_Intensities_PositionGuid_Id",
                table: "Intensities",
                columns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_Intensities",
                table: "Intensities",
                column: "Id");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_Impacts_PositionGuid_Id",
                table: "Impacts",
                columns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_Impacts",
                table: "Impacts",
                column: "Id");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_Urgencies_PositionGuid_Id",
                table: "Urgencies",
                columns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_Urgencies",
                table: "Urgencies",
                column: "Id");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_RiskIdentifications_PositionGuid_Id",
                table: "RiskIdentifications",
                columns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_RiskIdentifications",
                table: "RiskIdentifications",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_IdentificationManagementComments",
                table: "IdentificationManagementComments",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_IdentificationControlComments",
                table: "IdentificationControlComments",
                column: "Id");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_ImportLayouts_PositionGuid_Id",
                table: "ImportLayouts",
                columns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_ImportLayouts",
                table: "ImportLayouts",
                column: "Id");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_HazardTypes_PositionGuid_Id",
                table: "HazardTypes",
                columns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_HazardTypes",
                table: "HazardTypes",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_RiskGrades",
                table: "RiskGrades",
                column: "Id");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_RiskSeverities_PositionGuid_Id",
                table: "RiskSeverities",
                columns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_RiskSeverities",
                table: "RiskSeverities",
                column: "Id");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_ProcessSteps_PositionGuid_Id",
                table: "ProcessSteps",
                columns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_ProcessSteps",
                table: "ProcessSteps",
                column: "Id");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_EnvironmentalTemplateUnits_PositionGuid_Id",
                table: "EnvironmentalTemplateUnits",
                columns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_EnvironmentalTemplateUnits",
                table: "EnvironmentalTemplateUnits",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_EnvironmentalTemplateAspects",
                table: "EnvironmentalTemplateAspects",
                column: "Id");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_EnvironmentalTemplateActivities_PositionGuid_Id",
                table: "EnvironmentalTemplateActivities",
                columns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_EnvironmentalTemplateActivities",
                table: "EnvironmentalTemplateActivities",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_EnvironmentalAspectDefaults",
                table: "EnvironmentalAspectDefaults",
                column: "Id");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_EnvironmentalAssessments_PositionGuid_Id",
                table: "EnvironmentalAssessments",
                columns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_EnvironmentalAssessments",
                table: "EnvironmentalAssessments",
                column: "Id");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_EnvironmentalAssessmentDetails_PositionGuid_Id",
                table: "EnvironmentalAssessmentDetails",
                columns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_EnvironmentalAssessmentDetails",
                table: "EnvironmentalAssessmentDetails",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_EnvironmentalAspects",
                table: "EnvironmentalAspects",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_EnvironmentalEffectLinks",
                table: "EnvironmentalEffectLinks",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_EnvironmentalEffects",
                table: "EnvironmentalEffects",
                column: "Id");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_EnvironmentalActivities_PositionGuid_Id",
                table: "EnvironmentalActivities",
                columns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_EnvironmentalActivities",
                table: "EnvironmentalActivities",
                column: "Id");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_Durations_PositionGuid_Id",
                table: "Durations",
                columns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_Durations",
                table: "Durations",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ImportFields",
                table: "ImportFields",
                column: "Id");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_DominoEffects_PositionGuid_Id",
                table: "DominoEffects",
                columns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_DominoEffects",
                table: "DominoEffects",
                column: "Id");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_ControlHeaders_PositionGuid_Id",
                table: "ControlHeaders",
                columns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_ControlHeaders",
                table: "ControlHeaders",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ControlDetails",
                table: "ControlDetails",
                column: "Id");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_Consequences_PositionGuid_Id",
                table: "Consequences",
                columns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_Consequences",
                table: "Consequences",
                column: "Id");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_Complexities_PositionGuid_Id",
                table: "Complexities",
                columns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_Complexities",
                table: "Complexities",
                column: "Id");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_Compatibilities_PositionGuid_Id",
                table: "Compatibilities",
                columns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_Compatibilities",
                table: "Compatibilities",
                column: "Id");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_Approaches_PositionGuid_Id",
                table: "Approaches",
                columns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_Approaches",
                table: "Approaches",
                column: "Id");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_ImpactScopes_PositionGuid_Id",
                table: "ImpactScopes",
                columns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_ImpactScopes",
                table: "ImpactScopes",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_RiskFormPermissions",
                table: "RiskFormPermissions",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_RiskGrades_PositionGuid_ProbabilityId_ConsequenceId",
                table: "RiskGrades",
                columns: new[] { "PositionGuid", "ProbabilityId", "ConsequenceId" },
                unique: true,
                filter: "[ProbabilityId] IS NOT NULL AND [ConsequenceId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_RiskFormPermissions_PositionGuid_RiskAssessmentFormId",
                table: "RiskFormPermissions",
                columns: new[] { "PositionGuid", "RiskAssessmentFormId" },
                unique: true,
                filter: "[RiskAssessmentFormId] IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_Compatibilities_VentureColumns_PositionGuid_VentureColumnId",
                table: "Compatibilities",
                columns: new[] { "PositionGuid", "VentureColumnId" },
                principalTable: "VentureColumns",
                principalColumns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_ControlDetails_ControlHeaders_PositionGuid_ControlHeaderId",
                table: "ControlDetails",
                columns: new[] { "PositionGuid", "ControlHeaderId" },
                principalTable: "ControlHeaders",
                principalColumns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_ControlHeaders_ProcessPeriods_PositionGuid_ProcessPeriodId",
                table: "ControlHeaders",
                columns: new[] { "PositionGuid", "ProcessPeriodId" },
                principalTable: "ProcessPeriods",
                principalColumns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_ControlHeaders_ProcessSteps_PositionGuid_ProcessStepId",
                table: "ControlHeaders",
                columns: new[] { "PositionGuid", "ProcessStepId" },
                principalTable: "ProcessSteps",
                principalColumns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_ControlHeaders_RiskDetails_PositionGuid_RiskDetailId",
                table: "ControlHeaders",
                columns: new[] { "PositionGuid", "RiskDetailId" },
                principalTable: "RiskDetails",
                principalColumns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_ControlHeaders_RiskHeaders_PositionGuid_RiskHeaderId",
                table: "ControlHeaders",
                columns: new[] { "PositionGuid", "RiskHeaderId" },
                principalTable: "RiskHeaders",
                principalColumns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_EnvironmentalAssessmentDetails_EnvironmentalActivities_PositionGuid_EnvironmentalActivityId",
                table: "EnvironmentalAssessmentDetails",
                columns: new[] { "PositionGuid", "EnvironmentalActivityId" },
                principalTable: "EnvironmentalActivities",
                principalColumns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_EnvironmentalAssessmentDetails_EnvironmentalAssessments_PositionGuid_EnvironmentalAssessmentId",
                table: "EnvironmentalAssessmentDetails",
                columns: new[] { "PositionGuid", "EnvironmentalAssessmentId" },
                principalTable: "EnvironmentalAssessments",
                principalColumns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_EnvironmentalEffectLinks_EnvironmentalAssessmentDetails_PositionGuid_EnvironmentalAssessmentDetailId",
                table: "EnvironmentalEffectLinks",
                columns: new[] { "PositionGuid", "EnvironmentalAssessmentDetailId" },
                principalTable: "EnvironmentalAssessmentDetails",
                principalColumns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_EnvironmentalMeasurements_EnvironmentalAssessmentDetails_PositionGuid_EnvironmentalAssessmentDetailId",
                table: "EnvironmentalMeasurements",
                columns: new[] { "PositionGuid", "EnvironmentalAssessmentDetailId" },
                principalTable: "EnvironmentalAssessmentDetails",
                principalColumns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_EnvironmentalMeasurements_EnvironmentalParameters_PositionGuid_EnvironmentalParameterId",
                table: "EnvironmentalMeasurements",
                columns: new[] { "PositionGuid", "EnvironmentalParameterId" },
                principalTable: "EnvironmentalParameters",
                principalColumns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_EnvironmentalTemplateActivities_EnvironmentalActivities_PositionGuid_EnvironmentalActivityId",
                table: "EnvironmentalTemplateActivities",
                columns: new[] { "PositionGuid", "EnvironmentalActivityId" },
                principalTable: "EnvironmentalActivities",
                principalColumns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_EnvironmentalTemplateActivities_EnvironmentalTemplateUnits_PositionGuid_EnvironmentalTemplateUnitId",
                table: "EnvironmentalTemplateActivities",
                columns: new[] { "PositionGuid", "EnvironmentalTemplateUnitId" },
                principalTable: "EnvironmentalTemplateUnits",
                principalColumns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_EnvironmentalTemplateAspects_EnvironmentalTemplateActivities_PositionGuid_EnvironmentalTemplateActivityId",
                table: "EnvironmentalTemplateAspects",
                columns: new[] { "PositionGuid", "EnvironmentalTemplateActivityId" },
                principalTable: "EnvironmentalTemplateActivities",
                principalColumns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_IdentificationControlComments_RiskIdentifications_PositionGuid_RiskIdentificationId",
                table: "IdentificationControlComments",
                columns: new[] { "PositionGuid", "RiskIdentificationId" },
                principalTable: "RiskIdentifications",
                principalColumns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_IdentificationManagementComments_RiskIdentifications_PositionGuid_RiskIdentificationId",
                table: "IdentificationManagementComments",
                columns: new[] { "PositionGuid", "RiskIdentificationId" },
                principalTable: "RiskIdentifications",
                principalColumns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_ImportFields_ImportLayouts_PositionGuid_ImportLayoutId",
                table: "ImportFields",
                columns: new[] { "PositionGuid", "ImportLayoutId" },
                principalTable: "ImportLayouts",
                principalColumns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_Intensities_VentureColumns_PositionGuid_VentureColumnId",
                table: "Intensities",
                columns: new[] { "PositionGuid", "VentureColumnId" },
                principalTable: "VentureColumns",
                principalColumns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_JobHazardAnalyses_Intensities_PositionGuid_IntensityId",
                table: "JobHazardAnalyses",
                columns: new[] { "PositionGuid", "IntensityId" },
                principalTable: "Intensities",
                principalColumns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_JobHazardAnalyses_JobHazardPeriods_PositionGuid_JobHazardPeriodId",
                table: "JobHazardAnalyses",
                columns: new[] { "PositionGuid", "JobHazardPeriodId" },
                principalTable: "JobHazardPeriods",
                principalColumns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_JobHazardAnalyses_JobHazards_PositionGuid_JobHazardId",
                table: "JobHazardAnalyses",
                columns: new[] { "PositionGuid", "JobHazardId" },
                principalTable: "JobHazards",
                principalColumns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_JobHazardAnalyses_VentureProbabilities_PositionGuid_VentureProbabilityId",
                table: "JobHazardAnalyses",
                columns: new[] { "PositionGuid", "VentureProbabilityId" },
                principalTable: "VentureProbabilities",
                principalColumns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_JobHazardFactors_JobHazards_PositionGuid_JobHazardId",
                table: "JobHazardFactors",
                columns: new[] { "PositionGuid", "JobHazardId" },
                principalTable: "JobHazards",
                principalColumns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_JobHazards_HazardTypes_PositionGuid_HazardTypeId",
                table: "JobHazards",
                columns: new[] { "PositionGuid", "HazardTypeId" },
                principalTable: "HazardTypes",
                principalColumns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_JobHazards_JobHazardPeriods_PositionGuid_JobHazardPeriodId",
                table: "JobHazards",
                columns: new[] { "PositionGuid", "JobHazardPeriodId" },
                principalTable: "JobHazardPeriods",
                principalColumns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_JobHazards_ProcessPeriods_PositionGuid_ProcessPeriodId",
                table: "JobHazards",
                columns: new[] { "PositionGuid", "ProcessPeriodId" },
                principalTable: "ProcessPeriods",
                principalColumns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_JobHazards_ProcessSteps_PositionGuid_ProcessStepId",
                table: "JobHazards",
                columns: new[] { "PositionGuid", "ProcessStepId" },
                principalTable: "ProcessSteps",
                principalColumns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_ProcessPeriods_FormDefinitions_PositionGuid_FormDefinitionId",
                table: "ProcessPeriods",
                columns: new[] { "PositionGuid", "FormDefinitionId" },
                principalTable: "FormDefinitions",
                principalColumns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_RiskAnalyses_Consequences_PositionGuid_ConsequenceId",
                table: "RiskAnalyses",
                columns: new[] { "PositionGuid", "ConsequenceId" },
                principalTable: "Consequences",
                principalColumns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_RiskAnalyses_Probabilities_PositionGuid_ProbabilityId",
                table: "RiskAnalyses",
                columns: new[] { "PositionGuid", "ProbabilityId" },
                principalTable: "Probabilities",
                principalColumns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_RiskAnalyses_ProcessPeriods_PositionGuid_ProcessPeriodId",
                table: "RiskAnalyses",
                columns: new[] { "PositionGuid", "ProcessPeriodId" },
                principalTable: "ProcessPeriods",
                principalColumns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_RiskAnalyses_ProcessSteps_PositionGuid_ProcessStepId",
                table: "RiskAnalyses",
                columns: new[] { "PositionGuid", "ProcessStepId" },
                principalTable: "ProcessSteps",
                principalColumns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_RiskAnalyses_RiskRecords_PositionGuid_RiskRecordId",
                table: "RiskAnalyses",
                columns: new[] { "PositionGuid", "RiskRecordId" },
                principalTable: "RiskRecords",
                principalColumns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_RiskAnalysisLogs_Consequences_PositionGuid_ConsequenceAfterId",
                table: "RiskAnalysisLogs",
                columns: new[] { "PositionGuid", "ConsequenceAfterId" },
                principalTable: "Consequences",
                principalColumns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_RiskAnalysisLogs_Consequences_PositionGuid_ConsequenceBeforeId",
                table: "RiskAnalysisLogs",
                columns: new[] { "PositionGuid", "ConsequenceBeforeId" },
                principalTable: "Consequences",
                principalColumns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_RiskAnalysisLogs_Probabilities_PositionGuid_ProbabilityBeforeId",
                table: "RiskAnalysisLogs",
                columns: new[] { "PositionGuid", "ProbabilityBeforeId" },
                principalTable: "Probabilities",
                principalColumns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_RiskAnalysisLogs_ProcessPeriods_PositionGuid_ProcessPeriodId",
                table: "RiskAnalysisLogs",
                columns: new[] { "PositionGuid", "ProcessPeriodId" },
                principalTable: "ProcessPeriods",
                principalColumns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_RiskAnalysisLogs_ProcessSteps_PositionGuid_ProcessStepId",
                table: "RiskAnalysisLogs",
                columns: new[] { "PositionGuid", "ProcessStepId" },
                principalTable: "ProcessSteps",
                principalColumns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_RiskAnalysisLogs_RiskAnalyses_PositionGuid_RiskAnalysisId",
                table: "RiskAnalysisLogs",
                columns: new[] { "PositionGuid", "RiskAnalysisId" },
                principalTable: "RiskAnalyses",
                principalColumns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_RiskAnalysisLogs_RiskRecords_PositionGuid_RiskRecordId",
                table: "RiskAnalysisLogs",
                columns: new[] { "PositionGuid", "RiskRecordId" },
                principalTable: "RiskRecords",
                principalColumns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_RiskControls_RiskAnalyses_PositionGuid_RiskAnalysisId",
                table: "RiskControls",
                columns: new[] { "PositionGuid", "RiskAnalysisId" },
                principalTable: "RiskAnalyses",
                principalColumns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_RiskControls_RiskRecords_PositionGuid_RiskRecordId",
                table: "RiskControls",
                columns: new[] { "PositionGuid", "RiskRecordId" },
                principalTable: "RiskRecords",
                principalColumns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_RiskConversions_RiskHeaders_PositionGuid_RiskHeaderId",
                table: "RiskConversions",
                columns: new[] { "PositionGuid", "RiskHeaderId" },
                principalTable: "RiskHeaders",
                principalColumns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_RiskDetails_Consequences_PositionGuid_ConsequenceId",
                table: "RiskDetails",
                columns: new[] { "PositionGuid", "ConsequenceId" },
                principalTable: "Consequences",
                principalColumns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_RiskDetails_Probabilities_PositionGuid_ProbabilityId",
                table: "RiskDetails",
                columns: new[] { "PositionGuid", "ProbabilityId" },
                principalTable: "Probabilities",
                principalColumns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_RiskDetails_RiskHeaders_PositionGuid_RiskHeaderId",
                table: "RiskDetails",
                columns: new[] { "PositionGuid", "RiskHeaderId" },
                principalTable: "RiskHeaders",
                principalColumns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_RiskDetails_RiskTypes_PositionGuid_RiskTypeId",
                table: "RiskDetails",
                columns: new[] { "PositionGuid", "RiskTypeId" },
                principalTable: "RiskTypes",
                principalColumns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_RiskFormPermissions_RiskAssessmentForms_PositionGuid_RiskAssessmentFormId",
                table: "RiskFormPermissions",
                columns: new[] { "PositionGuid", "RiskAssessmentFormId" },
                principalTable: "RiskAssessmentForms",
                principalColumns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_RiskGrades_Consequences_PositionGuid_ConsequenceId",
                table: "RiskGrades",
                columns: new[] { "PositionGuid", "ConsequenceId" },
                principalTable: "Consequences",
                principalColumns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_RiskGrades_Probabilities_PositionGuid_ProbabilityId",
                table: "RiskGrades",
                columns: new[] { "PositionGuid", "ProbabilityId" },
                principalTable: "Probabilities",
                principalColumns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_RiskGrades_RiskSeverities_PositionGuid_RiskSeverityId",
                table: "RiskGrades",
                columns: new[] { "PositionGuid", "RiskSeverityId" },
                principalTable: "RiskSeverities",
                principalColumns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_RiskHeaders_ProcessPeriods_PositionGuid_ProcessPeriodId",
                table: "RiskHeaders",
                columns: new[] { "PositionGuid", "ProcessPeriodId" },
                principalTable: "ProcessPeriods",
                principalColumns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_RiskHeaders_ProcessSteps_PositionGuid_ProcessStepId",
                table: "RiskHeaders",
                columns: new[] { "PositionGuid", "ProcessStepId" },
                principalTable: "ProcessSteps",
                principalColumns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_RiskHeaders_RiskAssessmentForms_PositionGuid_RiskAssessmentFormId",
                table: "RiskHeaders",
                columns: new[] { "PositionGuid", "RiskAssessmentFormId" },
                principalTable: "RiskAssessmentForms",
                principalColumns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_RiskIdentifications_InternalRiskTypes_PositionGuid_InternalRiskTypeId",
                table: "RiskIdentifications",
                columns: new[] { "PositionGuid", "InternalRiskTypeId" },
                principalTable: "InternalRiskTypes",
                principalColumns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_RiskIdentifications_RiskDetails_PositionGuid_RiskDetailId",
                table: "RiskIdentifications",
                columns: new[] { "PositionGuid", "RiskDetailId" },
                principalTable: "RiskDetails",
                principalColumns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_RiskIdentifications_RiskHeaders_PositionGuid_RiskHeaderId",
                table: "RiskIdentifications",
                columns: new[] { "PositionGuid", "RiskHeaderId" },
                principalTable: "RiskHeaders",
                principalColumns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_RiskMitigationActions_RiskDetails_PositionGuid_RiskDetailId",
                table: "RiskMitigationActions",
                columns: new[] { "PositionGuid", "RiskDetailId" },
                principalTable: "RiskDetails",
                principalColumns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_RiskRecords_InternalRiskTypes_PositionGuid_InternalRiskTypeId",
                table: "RiskRecords",
                columns: new[] { "PositionGuid", "InternalRiskTypeId" },
                principalTable: "InternalRiskTypes",
                principalColumns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_RiskRecords_RiskAssessmentForms_PositionGuid_RiskAssessmentFormId",
                table: "RiskRecords",
                columns: new[] { "PositionGuid", "RiskAssessmentFormId" },
                principalTable: "RiskAssessmentForms",
                principalColumns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_RiskRecords_RiskTypes_PositionGuid_RiskTypeId",
                table: "RiskRecords",
                columns: new[] { "PositionGuid", "RiskTypeId" },
                principalTable: "RiskTypes",
                principalColumns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_RiskSeverities_Approaches_PositionGuid_ApproachId",
                table: "RiskSeverities",
                columns: new[] { "PositionGuid", "ApproachId" },
                principalTable: "Approaches",
                principalColumns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_VentureAgents_InternalRiskTypes_PositionGuid_AgentRiskTypeInsideId",
                table: "VentureAgents",
                columns: new[] { "PositionGuid", "AgentRiskTypeInsideId" },
                principalTable: "InternalRiskTypes",
                principalColumns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_VentureAgents_Ventures_PositionGuid_VentureId",
                table: "VentureAgents",
                columns: new[] { "PositionGuid", "VentureId" },
                principalTable: "Ventures",
                principalColumns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_VentureAnalyses_Compatibilities_PositionGuid_CompatibilityId",
                table: "VentureAnalyses",
                columns: new[] { "PositionGuid", "CompatibilityId" },
                principalTable: "Compatibilities",
                principalColumns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_VentureAnalyses_Complexities_PositionGuid_ComplexityId",
                table: "VentureAnalyses",
                columns: new[] { "PositionGuid", "ComplexityId" },
                principalTable: "Complexities",
                principalColumns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_VentureAnalyses_DominoEffects_PositionGuid_DominoEffectId",
                table: "VentureAnalyses",
                columns: new[] { "PositionGuid", "DominoEffectId" },
                principalTable: "DominoEffects",
                principalColumns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_VentureAnalyses_Durations_PositionGuid_DurationId",
                table: "VentureAnalyses",
                columns: new[] { "PositionGuid", "DurationId" },
                principalTable: "Durations",
                principalColumns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_VentureAnalyses_ImpactScopes_PositionGuid_ImpactScopeId",
                table: "VentureAnalyses",
                columns: new[] { "PositionGuid", "ImpactScopeId" },
                principalTable: "ImpactScopes",
                principalColumns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_VentureAnalyses_Impacts_PositionGuid_ImpactId",
                table: "VentureAnalyses",
                columns: new[] { "PositionGuid", "ImpactId" },
                principalTable: "Impacts",
                principalColumns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_VentureAnalyses_Intensities_PositionGuid_IntensityId",
                table: "VentureAnalyses",
                columns: new[] { "PositionGuid", "IntensityId" },
                principalTable: "Intensities",
                principalColumns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_VentureAnalyses_ProcessPeriods_PositionGuid_ProcessPeriodId",
                table: "VentureAnalyses",
                columns: new[] { "PositionGuid", "ProcessPeriodId" },
                principalTable: "ProcessPeriods",
                principalColumns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_VentureAnalyses_ProcessSteps_PositionGuid_ProcessStepId",
                table: "VentureAnalyses",
                columns: new[] { "PositionGuid", "ProcessStepId" },
                principalTable: "ProcessSteps",
                principalColumns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_VentureAnalyses_Urgencies_PositionGuid_UrgencyId",
                table: "VentureAnalyses",
                columns: new[] { "PositionGuid", "UrgencyId" },
                principalTable: "Urgencies",
                principalColumns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_VentureAnalyses_VenturePeriods_PositionGuid_VenturePeriodId",
                table: "VentureAnalyses",
                columns: new[] { "PositionGuid", "VenturePeriodId" },
                principalTable: "VenturePeriods",
                principalColumns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_VentureAnalyses_VentureProbabilities_PositionGuid_VentureProbabilityId",
                table: "VentureAnalyses",
                columns: new[] { "PositionGuid", "VentureProbabilityId" },
                principalTable: "VentureProbabilities",
                principalColumns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_VentureAnalyses_Ventures_PositionGuid_VentureId",
                table: "VentureAnalyses",
                columns: new[] { "PositionGuid", "VentureId" },
                principalTable: "Ventures",
                principalColumns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_VentureColumns_FormDefinitions_PositionGuid_FormDefinitionId",
                table: "VentureColumns",
                columns: new[] { "PositionGuid", "FormDefinitionId" },
                principalTable: "FormDefinitions",
                principalColumns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_VentureControls_FormDefinitions_PositionGuid_FormDefinitionId",
                table: "VentureControls",
                columns: new[] { "PositionGuid", "FormDefinitionId" },
                principalTable: "FormDefinitions",
                principalColumns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_VentureControls_VentureControlStatuses_PositionGuid_VentureControlStatusId",
                table: "VentureControls",
                columns: new[] { "PositionGuid", "VentureControlStatusId" },
                principalTable: "VentureControlStatuses",
                principalColumns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_VentureControls_VentureControlTypes_PositionGuid_VentureControlTypeId",
                table: "VentureControls",
                columns: new[] { "PositionGuid", "VentureControlTypeId" },
                principalTable: "VentureControlTypes",
                principalColumns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_VentureControls_Ventures_PositionGuid_VentureId",
                table: "VentureControls",
                columns: new[] { "PositionGuid", "VentureId" },
                principalTable: "Ventures",
                principalColumns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_VentureMerges_ProcessSteps_PositionGuid_LastProcessStepId",
                table: "VentureMerges",
                columns: new[] { "PositionGuid", "LastProcessStepId" },
                principalTable: "ProcessSteps",
                principalColumns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_VentureMerges_Ventures_PositionGuid_RelatedId",
                table: "VentureMerges",
                columns: new[] { "PositionGuid", "RelatedId" },
                principalTable: "Ventures",
                principalColumns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_VentureMerges_Ventures_PositionGuid_VentureId",
                table: "VentureMerges",
                columns: new[] { "PositionGuid", "VentureId" },
                principalTable: "Ventures",
                principalColumns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_VenturePositiveFactors_InternalRiskTypes_PositionGuid_PositiveRiskTypeInsideId",
                table: "VenturePositiveFactors",
                columns: new[] { "PositionGuid", "PositiveRiskTypeInsideId" },
                principalTable: "InternalRiskTypes",
                principalColumns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_VenturePositiveFactors_Ventures_PositionGuid_VentureId",
                table: "VenturePositiveFactors",
                columns: new[] { "PositionGuid", "VentureId" },
                principalTable: "Ventures",
                principalColumns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_VentureProbabilities_VentureColumns_PositionGuid_VentureColumnId",
                table: "VentureProbabilities",
                columns: new[] { "PositionGuid", "VentureColumnId" },
                principalTable: "VentureColumns",
                principalColumns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_VentureResponsibleUnits_VentureResponsibilities_PositionGuid_VentureResponsibilityId",
                table: "VentureResponsibleUnits",
                columns: new[] { "PositionGuid", "VentureResponsibilityId" },
                principalTable: "VentureResponsibilities",
                principalColumns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_Ventures_Impacts_PositionGuid_ImpactId",
                table: "Ventures",
                columns: new[] { "PositionGuid", "ImpactId" },
                principalTable: "Impacts",
                principalColumns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_Ventures_InternalRiskTypes_PositionGuid_InternalRiskTypeId",
                table: "Ventures",
                columns: new[] { "PositionGuid", "InternalRiskTypeId" },
                principalTable: "InternalRiskTypes",
                principalColumns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_Ventures_ProcessPeriods_PositionGuid_ProcessPeriodId",
                table: "Ventures",
                columns: new[] { "PositionGuid", "ProcessPeriodId" },
                principalTable: "ProcessPeriods",
                principalColumns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_Ventures_ProcessSteps_PositionGuid_ProcessStepId",
                table: "Ventures",
                columns: new[] { "PositionGuid", "ProcessStepId" },
                principalTable: "ProcessSteps",
                principalColumns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_Ventures_VenturePeriods_PositionGuid_PeriodId",
                table: "Ventures",
                columns: new[] { "PositionGuid", "PeriodId" },
                principalTable: "VenturePeriods",
                principalColumns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_Ventures_VentureResponses_PositionGuid_VentureResponseId",
                table: "Ventures",
                columns: new[] { "PositionGuid", "VentureResponseId" },
                principalTable: "VentureResponses",
                principalColumns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_VentureStrategyImpacts_RiskStrategies_PositionGuid_RiskStrategyId",
                table: "VentureStrategyImpacts",
                columns: new[] { "PositionGuid", "RiskStrategyId" },
                principalTable: "RiskStrategies",
                principalColumns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_VentureStrategyImpacts_StrategyImpactItems_PositionGuid_StrategyImpactItemId",
                table: "VentureStrategyImpacts",
                columns: new[] { "PositionGuid", "StrategyImpactItemId" },
                principalTable: "StrategyImpactItems",
                principalColumns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_VentureStrategyImpacts_Ventures_PositionGuid_VentureId",
                table: "VentureStrategyImpacts",
                columns: new[] { "PositionGuid", "VentureId" },
                principalTable: "Ventures",
                principalColumns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_Workflows_FormDefinitions_PositionGuid_FormDefinitionId",
                table: "Workflows",
                columns: new[] { "PositionGuid", "FormDefinitionId" },
                principalTable: "FormDefinitions",
                principalColumns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_Workflows_ProcessSteps_PositionGuid_ProcessStepId",
                table: "Workflows",
                columns: new[] { "PositionGuid", "ProcessStepId" },
                principalTable: "ProcessSteps",
                principalColumns: new[] { "PositionGuid", "Id" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Compatibilities_VentureColumns_PositionGuid_VentureColumnId",
                table: "Compatibilities");

            migrationBuilder.DropForeignKey(
                name: "FK_ControlDetails_ControlHeaders_PositionGuid_ControlHeaderId",
                table: "ControlDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_ControlHeaders_ProcessPeriods_PositionGuid_ProcessPeriodId",
                table: "ControlHeaders");

            migrationBuilder.DropForeignKey(
                name: "FK_ControlHeaders_ProcessSteps_PositionGuid_ProcessStepId",
                table: "ControlHeaders");

            migrationBuilder.DropForeignKey(
                name: "FK_ControlHeaders_RiskDetails_PositionGuid_RiskDetailId",
                table: "ControlHeaders");

            migrationBuilder.DropForeignKey(
                name: "FK_ControlHeaders_RiskHeaders_PositionGuid_RiskHeaderId",
                table: "ControlHeaders");

            migrationBuilder.DropForeignKey(
                name: "FK_EnvironmentalAssessmentDetails_EnvironmentalActivities_PositionGuid_EnvironmentalActivityId",
                table: "EnvironmentalAssessmentDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_EnvironmentalAssessmentDetails_EnvironmentalAssessments_PositionGuid_EnvironmentalAssessmentId",
                table: "EnvironmentalAssessmentDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_EnvironmentalEffectLinks_EnvironmentalAssessmentDetails_PositionGuid_EnvironmentalAssessmentDetailId",
                table: "EnvironmentalEffectLinks");

            migrationBuilder.DropForeignKey(
                name: "FK_EnvironmentalMeasurements_EnvironmentalAssessmentDetails_PositionGuid_EnvironmentalAssessmentDetailId",
                table: "EnvironmentalMeasurements");

            migrationBuilder.DropForeignKey(
                name: "FK_EnvironmentalMeasurements_EnvironmentalParameters_PositionGuid_EnvironmentalParameterId",
                table: "EnvironmentalMeasurements");

            migrationBuilder.DropForeignKey(
                name: "FK_EnvironmentalTemplateActivities_EnvironmentalActivities_PositionGuid_EnvironmentalActivityId",
                table: "EnvironmentalTemplateActivities");

            migrationBuilder.DropForeignKey(
                name: "FK_EnvironmentalTemplateActivities_EnvironmentalTemplateUnits_PositionGuid_EnvironmentalTemplateUnitId",
                table: "EnvironmentalTemplateActivities");

            migrationBuilder.DropForeignKey(
                name: "FK_EnvironmentalTemplateAspects_EnvironmentalTemplateActivities_PositionGuid_EnvironmentalTemplateActivityId",
                table: "EnvironmentalTemplateAspects");

            migrationBuilder.DropForeignKey(
                name: "FK_IdentificationControlComments_RiskIdentifications_PositionGuid_RiskIdentificationId",
                table: "IdentificationControlComments");

            migrationBuilder.DropForeignKey(
                name: "FK_IdentificationManagementComments_RiskIdentifications_PositionGuid_RiskIdentificationId",
                table: "IdentificationManagementComments");

            migrationBuilder.DropForeignKey(
                name: "FK_ImportFields_ImportLayouts_PositionGuid_ImportLayoutId",
                table: "ImportFields");

            migrationBuilder.DropForeignKey(
                name: "FK_Intensities_VentureColumns_PositionGuid_VentureColumnId",
                table: "Intensities");

            migrationBuilder.DropForeignKey(
                name: "FK_JobHazardAnalyses_Intensities_PositionGuid_IntensityId",
                table: "JobHazardAnalyses");

            migrationBuilder.DropForeignKey(
                name: "FK_JobHazardAnalyses_JobHazardPeriods_PositionGuid_JobHazardPeriodId",
                table: "JobHazardAnalyses");

            migrationBuilder.DropForeignKey(
                name: "FK_JobHazardAnalyses_JobHazards_PositionGuid_JobHazardId",
                table: "JobHazardAnalyses");

            migrationBuilder.DropForeignKey(
                name: "FK_JobHazardAnalyses_VentureProbabilities_PositionGuid_VentureProbabilityId",
                table: "JobHazardAnalyses");

            migrationBuilder.DropForeignKey(
                name: "FK_JobHazardFactors_JobHazards_PositionGuid_JobHazardId",
                table: "JobHazardFactors");

            migrationBuilder.DropForeignKey(
                name: "FK_JobHazards_HazardTypes_PositionGuid_HazardTypeId",
                table: "JobHazards");

            migrationBuilder.DropForeignKey(
                name: "FK_JobHazards_JobHazardPeriods_PositionGuid_JobHazardPeriodId",
                table: "JobHazards");

            migrationBuilder.DropForeignKey(
                name: "FK_JobHazards_ProcessPeriods_PositionGuid_ProcessPeriodId",
                table: "JobHazards");

            migrationBuilder.DropForeignKey(
                name: "FK_JobHazards_ProcessSteps_PositionGuid_ProcessStepId",
                table: "JobHazards");

            migrationBuilder.DropForeignKey(
                name: "FK_ProcessPeriods_FormDefinitions_PositionGuid_FormDefinitionId",
                table: "ProcessPeriods");

            migrationBuilder.DropForeignKey(
                name: "FK_RiskAnalyses_Consequences_PositionGuid_ConsequenceId",
                table: "RiskAnalyses");

            migrationBuilder.DropForeignKey(
                name: "FK_RiskAnalyses_Probabilities_PositionGuid_ProbabilityId",
                table: "RiskAnalyses");

            migrationBuilder.DropForeignKey(
                name: "FK_RiskAnalyses_ProcessPeriods_PositionGuid_ProcessPeriodId",
                table: "RiskAnalyses");

            migrationBuilder.DropForeignKey(
                name: "FK_RiskAnalyses_ProcessSteps_PositionGuid_ProcessStepId",
                table: "RiskAnalyses");

            migrationBuilder.DropForeignKey(
                name: "FK_RiskAnalyses_RiskRecords_PositionGuid_RiskRecordId",
                table: "RiskAnalyses");

            migrationBuilder.DropForeignKey(
                name: "FK_RiskAnalysisLogs_Consequences_PositionGuid_ConsequenceAfterId",
                table: "RiskAnalysisLogs");

            migrationBuilder.DropForeignKey(
                name: "FK_RiskAnalysisLogs_Consequences_PositionGuid_ConsequenceBeforeId",
                table: "RiskAnalysisLogs");

            migrationBuilder.DropForeignKey(
                name: "FK_RiskAnalysisLogs_Probabilities_PositionGuid_ProbabilityBeforeId",
                table: "RiskAnalysisLogs");

            migrationBuilder.DropForeignKey(
                name: "FK_RiskAnalysisLogs_ProcessPeriods_PositionGuid_ProcessPeriodId",
                table: "RiskAnalysisLogs");

            migrationBuilder.DropForeignKey(
                name: "FK_RiskAnalysisLogs_ProcessSteps_PositionGuid_ProcessStepId",
                table: "RiskAnalysisLogs");

            migrationBuilder.DropForeignKey(
                name: "FK_RiskAnalysisLogs_RiskAnalyses_PositionGuid_RiskAnalysisId",
                table: "RiskAnalysisLogs");

            migrationBuilder.DropForeignKey(
                name: "FK_RiskAnalysisLogs_RiskRecords_PositionGuid_RiskRecordId",
                table: "RiskAnalysisLogs");

            migrationBuilder.DropForeignKey(
                name: "FK_RiskControls_RiskAnalyses_PositionGuid_RiskAnalysisId",
                table: "RiskControls");

            migrationBuilder.DropForeignKey(
                name: "FK_RiskControls_RiskRecords_PositionGuid_RiskRecordId",
                table: "RiskControls");

            migrationBuilder.DropForeignKey(
                name: "FK_RiskConversions_RiskHeaders_PositionGuid_RiskHeaderId",
                table: "RiskConversions");

            migrationBuilder.DropForeignKey(
                name: "FK_RiskDetails_Consequences_PositionGuid_ConsequenceId",
                table: "RiskDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_RiskDetails_Probabilities_PositionGuid_ProbabilityId",
                table: "RiskDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_RiskDetails_RiskHeaders_PositionGuid_RiskHeaderId",
                table: "RiskDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_RiskDetails_RiskTypes_PositionGuid_RiskTypeId",
                table: "RiskDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_RiskFormPermissions_RiskAssessmentForms_PositionGuid_RiskAssessmentFormId",
                table: "RiskFormPermissions");

            migrationBuilder.DropForeignKey(
                name: "FK_RiskGrades_Consequences_PositionGuid_ConsequenceId",
                table: "RiskGrades");

            migrationBuilder.DropForeignKey(
                name: "FK_RiskGrades_Probabilities_PositionGuid_ProbabilityId",
                table: "RiskGrades");

            migrationBuilder.DropForeignKey(
                name: "FK_RiskGrades_RiskSeverities_PositionGuid_RiskSeverityId",
                table: "RiskGrades");

            migrationBuilder.DropForeignKey(
                name: "FK_RiskHeaders_ProcessPeriods_PositionGuid_ProcessPeriodId",
                table: "RiskHeaders");

            migrationBuilder.DropForeignKey(
                name: "FK_RiskHeaders_ProcessSteps_PositionGuid_ProcessStepId",
                table: "RiskHeaders");

            migrationBuilder.DropForeignKey(
                name: "FK_RiskHeaders_RiskAssessmentForms_PositionGuid_RiskAssessmentFormId",
                table: "RiskHeaders");

            migrationBuilder.DropForeignKey(
                name: "FK_RiskIdentifications_InternalRiskTypes_PositionGuid_InternalRiskTypeId",
                table: "RiskIdentifications");

            migrationBuilder.DropForeignKey(
                name: "FK_RiskIdentifications_RiskDetails_PositionGuid_RiskDetailId",
                table: "RiskIdentifications");

            migrationBuilder.DropForeignKey(
                name: "FK_RiskIdentifications_RiskHeaders_PositionGuid_RiskHeaderId",
                table: "RiskIdentifications");

            migrationBuilder.DropForeignKey(
                name: "FK_RiskMitigationActions_RiskDetails_PositionGuid_RiskDetailId",
                table: "RiskMitigationActions");

            migrationBuilder.DropForeignKey(
                name: "FK_RiskRecords_InternalRiskTypes_PositionGuid_InternalRiskTypeId",
                table: "RiskRecords");

            migrationBuilder.DropForeignKey(
                name: "FK_RiskRecords_RiskAssessmentForms_PositionGuid_RiskAssessmentFormId",
                table: "RiskRecords");

            migrationBuilder.DropForeignKey(
                name: "FK_RiskRecords_RiskTypes_PositionGuid_RiskTypeId",
                table: "RiskRecords");

            migrationBuilder.DropForeignKey(
                name: "FK_RiskSeverities_Approaches_PositionGuid_ApproachId",
                table: "RiskSeverities");

            migrationBuilder.DropForeignKey(
                name: "FK_VentureAgents_InternalRiskTypes_PositionGuid_AgentRiskTypeInsideId",
                table: "VentureAgents");

            migrationBuilder.DropForeignKey(
                name: "FK_VentureAgents_Ventures_PositionGuid_VentureId",
                table: "VentureAgents");

            migrationBuilder.DropForeignKey(
                name: "FK_VentureAnalyses_Compatibilities_PositionGuid_CompatibilityId",
                table: "VentureAnalyses");

            migrationBuilder.DropForeignKey(
                name: "FK_VentureAnalyses_Complexities_PositionGuid_ComplexityId",
                table: "VentureAnalyses");

            migrationBuilder.DropForeignKey(
                name: "FK_VentureAnalyses_DominoEffects_PositionGuid_DominoEffectId",
                table: "VentureAnalyses");

            migrationBuilder.DropForeignKey(
                name: "FK_VentureAnalyses_Durations_PositionGuid_DurationId",
                table: "VentureAnalyses");

            migrationBuilder.DropForeignKey(
                name: "FK_VentureAnalyses_ImpactScopes_PositionGuid_ImpactScopeId",
                table: "VentureAnalyses");

            migrationBuilder.DropForeignKey(
                name: "FK_VentureAnalyses_Impacts_PositionGuid_ImpactId",
                table: "VentureAnalyses");

            migrationBuilder.DropForeignKey(
                name: "FK_VentureAnalyses_Intensities_PositionGuid_IntensityId",
                table: "VentureAnalyses");

            migrationBuilder.DropForeignKey(
                name: "FK_VentureAnalyses_ProcessPeriods_PositionGuid_ProcessPeriodId",
                table: "VentureAnalyses");

            migrationBuilder.DropForeignKey(
                name: "FK_VentureAnalyses_ProcessSteps_PositionGuid_ProcessStepId",
                table: "VentureAnalyses");

            migrationBuilder.DropForeignKey(
                name: "FK_VentureAnalyses_Urgencies_PositionGuid_UrgencyId",
                table: "VentureAnalyses");

            migrationBuilder.DropForeignKey(
                name: "FK_VentureAnalyses_VenturePeriods_PositionGuid_VenturePeriodId",
                table: "VentureAnalyses");

            migrationBuilder.DropForeignKey(
                name: "FK_VentureAnalyses_VentureProbabilities_PositionGuid_VentureProbabilityId",
                table: "VentureAnalyses");

            migrationBuilder.DropForeignKey(
                name: "FK_VentureAnalyses_Ventures_PositionGuid_VentureId",
                table: "VentureAnalyses");

            migrationBuilder.DropForeignKey(
                name: "FK_VentureColumns_FormDefinitions_PositionGuid_FormDefinitionId",
                table: "VentureColumns");

            migrationBuilder.DropForeignKey(
                name: "FK_VentureControls_FormDefinitions_PositionGuid_FormDefinitionId",
                table: "VentureControls");

            migrationBuilder.DropForeignKey(
                name: "FK_VentureControls_VentureControlStatuses_PositionGuid_VentureControlStatusId",
                table: "VentureControls");

            migrationBuilder.DropForeignKey(
                name: "FK_VentureControls_VentureControlTypes_PositionGuid_VentureControlTypeId",
                table: "VentureControls");

            migrationBuilder.DropForeignKey(
                name: "FK_VentureControls_Ventures_PositionGuid_VentureId",
                table: "VentureControls");

            migrationBuilder.DropForeignKey(
                name: "FK_VentureMerges_ProcessSteps_PositionGuid_LastProcessStepId",
                table: "VentureMerges");

            migrationBuilder.DropForeignKey(
                name: "FK_VentureMerges_Ventures_PositionGuid_RelatedId",
                table: "VentureMerges");

            migrationBuilder.DropForeignKey(
                name: "FK_VentureMerges_Ventures_PositionGuid_VentureId",
                table: "VentureMerges");

            migrationBuilder.DropForeignKey(
                name: "FK_VenturePositiveFactors_InternalRiskTypes_PositionGuid_PositiveRiskTypeInsideId",
                table: "VenturePositiveFactors");

            migrationBuilder.DropForeignKey(
                name: "FK_VenturePositiveFactors_Ventures_PositionGuid_VentureId",
                table: "VenturePositiveFactors");

            migrationBuilder.DropForeignKey(
                name: "FK_VentureProbabilities_VentureColumns_PositionGuid_VentureColumnId",
                table: "VentureProbabilities");

            migrationBuilder.DropForeignKey(
                name: "FK_VentureResponsibleUnits_VentureResponsibilities_PositionGuid_VentureResponsibilityId",
                table: "VentureResponsibleUnits");

            migrationBuilder.DropForeignKey(
                name: "FK_Ventures_Impacts_PositionGuid_ImpactId",
                table: "Ventures");

            migrationBuilder.DropForeignKey(
                name: "FK_Ventures_InternalRiskTypes_PositionGuid_InternalRiskTypeId",
                table: "Ventures");

            migrationBuilder.DropForeignKey(
                name: "FK_Ventures_ProcessPeriods_PositionGuid_ProcessPeriodId",
                table: "Ventures");

            migrationBuilder.DropForeignKey(
                name: "FK_Ventures_ProcessSteps_PositionGuid_ProcessStepId",
                table: "Ventures");

            migrationBuilder.DropForeignKey(
                name: "FK_Ventures_VenturePeriods_PositionGuid_PeriodId",
                table: "Ventures");

            migrationBuilder.DropForeignKey(
                name: "FK_Ventures_VentureResponses_PositionGuid_VentureResponseId",
                table: "Ventures");

            migrationBuilder.DropForeignKey(
                name: "FK_VentureStrategyImpacts_RiskStrategies_PositionGuid_RiskStrategyId",
                table: "VentureStrategyImpacts");

            migrationBuilder.DropForeignKey(
                name: "FK_VentureStrategyImpacts_StrategyImpactItems_PositionGuid_StrategyImpactItemId",
                table: "VentureStrategyImpacts");

            migrationBuilder.DropForeignKey(
                name: "FK_VentureStrategyImpacts_Ventures_PositionGuid_VentureId",
                table: "VentureStrategyImpacts");

            migrationBuilder.DropForeignKey(
                name: "FK_Workflows_FormDefinitions_PositionGuid_FormDefinitionId",
                table: "Workflows");

            migrationBuilder.DropForeignKey(
                name: "FK_Workflows_ProcessSteps_PositionGuid_ProcessStepId",
                table: "Workflows");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Workflows",
                table: "Workflows");

            migrationBuilder.DropPrimaryKey(
                name: "PK_VentureStrategyImpacts",
                table: "VentureStrategyImpacts");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_Ventures_PositionGuid_Id",
                table: "Ventures");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Ventures",
                table: "Ventures");

            migrationBuilder.DropPrimaryKey(
                name: "PK_VentureResponsibleUnits",
                table: "VentureResponsibleUnits");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_VentureResponsibilities_PositionGuid_Id",
                table: "VentureResponsibilities");

            migrationBuilder.DropPrimaryKey(
                name: "PK_VentureResponsibilities",
                table: "VentureResponsibilities");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_VentureResponses_PositionGuid_Id",
                table: "VentureResponses");

            migrationBuilder.DropPrimaryKey(
                name: "PK_VentureResponses",
                table: "VentureResponses");

            migrationBuilder.DropPrimaryKey(
                name: "PK_VentureRelations",
                table: "VentureRelations");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_VentureProbabilities_PositionGuid_Id",
                table: "VentureProbabilities");

            migrationBuilder.DropPrimaryKey(
                name: "PK_VentureProbabilities",
                table: "VentureProbabilities");

            migrationBuilder.DropPrimaryKey(
                name: "PK_VenturePositiveFactors",
                table: "VenturePositiveFactors");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_VenturePeriods_PositionGuid_Id",
                table: "VenturePeriods");

            migrationBuilder.DropPrimaryKey(
                name: "PK_VenturePeriods",
                table: "VenturePeriods");

            migrationBuilder.DropPrimaryKey(
                name: "PK_VentureMerges",
                table: "VentureMerges");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_VentureControlTypes_PositionGuid_Id",
                table: "VentureControlTypes");

            migrationBuilder.DropPrimaryKey(
                name: "PK_VentureControlTypes",
                table: "VentureControlTypes");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_VentureControlStatuses_PositionGuid_Id",
                table: "VentureControlStatuses");

            migrationBuilder.DropPrimaryKey(
                name: "PK_VentureControlStatuses",
                table: "VentureControlStatuses");

            migrationBuilder.DropPrimaryKey(
                name: "PK_VentureControls",
                table: "VentureControls");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_VentureColumns_PositionGuid_Id",
                table: "VentureColumns");

            migrationBuilder.DropPrimaryKey(
                name: "PK_VentureColumns",
                table: "VentureColumns");

            migrationBuilder.DropPrimaryKey(
                name: "PK_VentureAnalyses",
                table: "VentureAnalyses");

            migrationBuilder.DropPrimaryKey(
                name: "PK_VentureAgents",
                table: "VentureAgents");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_Urgencies_PositionGuid_Id",
                table: "Urgencies");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Urgencies",
                table: "Urgencies");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_StrategyImpactItems_PositionGuid_Id",
                table: "StrategyImpactItems");

            migrationBuilder.DropPrimaryKey(
                name: "PK_StrategyImpactItems",
                table: "StrategyImpactItems");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_RiskTypes_PositionGuid_Id",
                table: "RiskTypes");

            migrationBuilder.DropPrimaryKey(
                name: "PK_RiskTypes",
                table: "RiskTypes");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_RiskStrategies_PositionGuid_Id",
                table: "RiskStrategies");

            migrationBuilder.DropPrimaryKey(
                name: "PK_RiskStrategies",
                table: "RiskStrategies");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_RiskSeverities_PositionGuid_Id",
                table: "RiskSeverities");

            migrationBuilder.DropPrimaryKey(
                name: "PK_RiskSeverities",
                table: "RiskSeverities");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_RiskRecords_PositionGuid_Id",
                table: "RiskRecords");

            migrationBuilder.DropPrimaryKey(
                name: "PK_RiskRecords",
                table: "RiskRecords");

            migrationBuilder.DropPrimaryKey(
                name: "PK_RiskMitigationActions",
                table: "RiskMitigationActions");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_RiskIdentifications_PositionGuid_Id",
                table: "RiskIdentifications");

            migrationBuilder.DropPrimaryKey(
                name: "PK_RiskIdentifications",
                table: "RiskIdentifications");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_RiskHeaders_PositionGuid_Id",
                table: "RiskHeaders");

            migrationBuilder.DropPrimaryKey(
                name: "PK_RiskHeaders",
                table: "RiskHeaders");

            migrationBuilder.DropPrimaryKey(
                name: "PK_RiskGrades",
                table: "RiskGrades");

            migrationBuilder.DropIndex(
                name: "IX_RiskGrades_PositionGuid_ProbabilityId_ConsequenceId",
                table: "RiskGrades");

            migrationBuilder.DropPrimaryKey(
                name: "PK_RiskFormPermissions",
                table: "RiskFormPermissions");

            migrationBuilder.DropIndex(
                name: "IX_RiskFormPermissions_PositionGuid_RiskAssessmentFormId",
                table: "RiskFormPermissions");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_RiskDetails_PositionGuid_Id",
                table: "RiskDetails");

            migrationBuilder.DropPrimaryKey(
                name: "PK_RiskDetails",
                table: "RiskDetails");

            migrationBuilder.DropPrimaryKey(
                name: "PK_RiskConversions",
                table: "RiskConversions");

            migrationBuilder.DropPrimaryKey(
                name: "PK_RiskControls",
                table: "RiskControls");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_RiskAssessmentForms_PositionGuid_Id",
                table: "RiskAssessmentForms");

            migrationBuilder.DropPrimaryKey(
                name: "PK_RiskAssessmentForms",
                table: "RiskAssessmentForms");

            migrationBuilder.DropPrimaryKey(
                name: "PK_RiskAnalysisLogs",
                table: "RiskAnalysisLogs");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_RiskAnalyses_PositionGuid_Id",
                table: "RiskAnalyses");

            migrationBuilder.DropPrimaryKey(
                name: "PK_RiskAnalyses",
                table: "RiskAnalyses");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_ProcessSteps_PositionGuid_Id",
                table: "ProcessSteps");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ProcessSteps",
                table: "ProcessSteps");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_ProcessPeriods_PositionGuid_Id",
                table: "ProcessPeriods");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ProcessPeriods",
                table: "ProcessPeriods");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_Probabilities_PositionGuid_Id",
                table: "Probabilities");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Probabilities",
                table: "Probabilities");

            migrationBuilder.DropPrimaryKey(
                name: "PK_OperationLogs",
                table: "OperationLogs");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_JobHazards_PositionGuid_Id",
                table: "JobHazards");

            migrationBuilder.DropPrimaryKey(
                name: "PK_JobHazards",
                table: "JobHazards");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_JobHazardPeriods_PositionGuid_Id",
                table: "JobHazardPeriods");

            migrationBuilder.DropPrimaryKey(
                name: "PK_JobHazardPeriods",
                table: "JobHazardPeriods");

            migrationBuilder.DropPrimaryKey(
                name: "PK_JobHazardFactors",
                table: "JobHazardFactors");

            migrationBuilder.DropPrimaryKey(
                name: "PK_JobHazardAnalyses",
                table: "JobHazardAnalyses");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_InternalRiskTypes_PositionGuid_Id",
                table: "InternalRiskTypes");

            migrationBuilder.DropPrimaryKey(
                name: "PK_InternalRiskTypes",
                table: "InternalRiskTypes");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_Intensities_PositionGuid_Id",
                table: "Intensities");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Intensities",
                table: "Intensities");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_ImportLayouts_PositionGuid_Id",
                table: "ImportLayouts");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ImportLayouts",
                table: "ImportLayouts");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ImportFields",
                table: "ImportFields");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_ImpactScopes_PositionGuid_Id",
                table: "ImpactScopes");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ImpactScopes",
                table: "ImpactScopes");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_Impacts_PositionGuid_Id",
                table: "Impacts");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Impacts",
                table: "Impacts");

            migrationBuilder.DropPrimaryKey(
                name: "PK_IdentificationManagementComments",
                table: "IdentificationManagementComments");

            migrationBuilder.DropPrimaryKey(
                name: "PK_IdentificationControlComments",
                table: "IdentificationControlComments");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_HazardTypes_PositionGuid_Id",
                table: "HazardTypes");

            migrationBuilder.DropPrimaryKey(
                name: "PK_HazardTypes",
                table: "HazardTypes");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_FormDefinitions_PositionGuid_Id",
                table: "FormDefinitions");

            migrationBuilder.DropPrimaryKey(
                name: "PK_FormDefinitions",
                table: "FormDefinitions");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_EnvironmentalTemplateUnits_PositionGuid_Id",
                table: "EnvironmentalTemplateUnits");

            migrationBuilder.DropPrimaryKey(
                name: "PK_EnvironmentalTemplateUnits",
                table: "EnvironmentalTemplateUnits");

            migrationBuilder.DropPrimaryKey(
                name: "PK_EnvironmentalTemplateAspects",
                table: "EnvironmentalTemplateAspects");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_EnvironmentalTemplateActivities_PositionGuid_Id",
                table: "EnvironmentalTemplateActivities");

            migrationBuilder.DropPrimaryKey(
                name: "PK_EnvironmentalTemplateActivities",
                table: "EnvironmentalTemplateActivities");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_EnvironmentalParameters_PositionGuid_Id",
                table: "EnvironmentalParameters");

            migrationBuilder.DropPrimaryKey(
                name: "PK_EnvironmentalParameters",
                table: "EnvironmentalParameters");

            migrationBuilder.DropPrimaryKey(
                name: "PK_EnvironmentalMeasurements",
                table: "EnvironmentalMeasurements");

            migrationBuilder.DropPrimaryKey(
                name: "PK_EnvironmentalEffects",
                table: "EnvironmentalEffects");

            migrationBuilder.DropPrimaryKey(
                name: "PK_EnvironmentalEffectLinks",
                table: "EnvironmentalEffectLinks");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_EnvironmentalAssessments_PositionGuid_Id",
                table: "EnvironmentalAssessments");

            migrationBuilder.DropPrimaryKey(
                name: "PK_EnvironmentalAssessments",
                table: "EnvironmentalAssessments");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_EnvironmentalAssessmentDetails_PositionGuid_Id",
                table: "EnvironmentalAssessmentDetails");

            migrationBuilder.DropPrimaryKey(
                name: "PK_EnvironmentalAssessmentDetails",
                table: "EnvironmentalAssessmentDetails");

            migrationBuilder.DropPrimaryKey(
                name: "PK_EnvironmentalAspects",
                table: "EnvironmentalAspects");

            migrationBuilder.DropPrimaryKey(
                name: "PK_EnvironmentalAspectDefaults",
                table: "EnvironmentalAspectDefaults");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_EnvironmentalActivities_PositionGuid_Id",
                table: "EnvironmentalActivities");

            migrationBuilder.DropPrimaryKey(
                name: "PK_EnvironmentalActivities",
                table: "EnvironmentalActivities");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_Durations_PositionGuid_Id",
                table: "Durations");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Durations",
                table: "Durations");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_DominoEffects_PositionGuid_Id",
                table: "DominoEffects");

            migrationBuilder.DropPrimaryKey(
                name: "PK_DominoEffects",
                table: "DominoEffects");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_ControlHeaders_PositionGuid_Id",
                table: "ControlHeaders");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ControlHeaders",
                table: "ControlHeaders");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ControlDetails",
                table: "ControlDetails");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_Consequences_PositionGuid_Id",
                table: "Consequences");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Consequences",
                table: "Consequences");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_Complexities_PositionGuid_Id",
                table: "Complexities");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Complexities",
                table: "Complexities");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_Compatibilities_PositionGuid_Id",
                table: "Compatibilities");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Compatibilities",
                table: "Compatibilities");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_Approaches_PositionGuid_Id",
                table: "Approaches");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Approaches",
                table: "Approaches");

            migrationBuilder.RenameTable(
                name: "Workflows",
                newName: "WorkFlow");

            migrationBuilder.RenameTable(
                name: "VentureStrategyImpacts",
                newName: "VentureStrategyImpact");

            migrationBuilder.RenameTable(
                name: "Ventures",
                newName: "Venture");

            migrationBuilder.RenameTable(
                name: "VentureResponsibleUnits",
                newName: "RelationOfficeVenture");

            migrationBuilder.RenameTable(
                name: "VentureResponsibilities",
                newName: "RelationPersVenture");

            migrationBuilder.RenameTable(
                name: "VentureResponses",
                newName: "VentureResponse");

            migrationBuilder.RenameTable(
                name: "VentureRelations",
                newName: "VentureRelation");

            migrationBuilder.RenameTable(
                name: "VentureProbabilities",
                newName: "Tbl_Probability");

            migrationBuilder.RenameTable(
                name: "VenturePositiveFactors",
                newName: "VenturePositive");

            migrationBuilder.RenameTable(
                name: "VenturePeriods",
                newName: "VenturePeriod");

            migrationBuilder.RenameTable(
                name: "VentureMerges",
                newName: "VentureMerge");

            migrationBuilder.RenameTable(
                name: "VentureControlTypes",
                newName: "VentureControliType");

            migrationBuilder.RenameTable(
                name: "VentureControlStatuses",
                newName: "VentureControliState");

            migrationBuilder.RenameTable(
                name: "VentureControls",
                newName: "VentureControli");

            migrationBuilder.RenameTable(
                name: "VentureColumns",
                newName: "VentureColumnName");

            migrationBuilder.RenameTable(
                name: "VentureAnalyses",
                newName: "VentureAnalize");

            migrationBuilder.RenameTable(
                name: "VentureAgents",
                newName: "VentureAgent");

            migrationBuilder.RenameTable(
                name: "Urgencies",
                newName: "Imediacy");

            migrationBuilder.RenameTable(
                name: "StrategyImpactItems",
                newName: "StraImpactItem");

            migrationBuilder.RenameTable(
                name: "RiskTypes",
                newName: "RiskType");

            migrationBuilder.RenameTable(
                name: "RiskStrategies",
                newName: "Strategies");

            migrationBuilder.RenameTable(
                name: "RiskSeverities",
                newName: "ForceRisk");

            migrationBuilder.RenameTable(
                name: "RiskRecords",
                newName: "RiskMain");

            migrationBuilder.RenameTable(
                name: "RiskMitigationActions",
                newName: "RiskActions");

            migrationBuilder.RenameTable(
                name: "RiskIdentifications",
                newName: "IdentityHdr");

            migrationBuilder.RenameTable(
                name: "RiskHeaders",
                newName: "RiskHdr");

            migrationBuilder.RenameTable(
                name: "RiskGrades",
                newName: "GradeRisk");

            migrationBuilder.RenameTable(
                name: "RiskFormPermissions",
                newName: "AccessRiskForms");

            migrationBuilder.RenameTable(
                name: "RiskDetails",
                newName: "RiskDtl");

            migrationBuilder.RenameTable(
                name: "RiskConversions",
                newName: "TblConvertRisk");

            migrationBuilder.RenameTable(
                name: "RiskControls",
                newName: "RiskControl");

            migrationBuilder.RenameTable(
                name: "RiskAssessmentForms",
                newName: "RiskForms");

            migrationBuilder.RenameTable(
                name: "RiskAnalysisLogs",
                newName: "RiskAnalizeLog");

            migrationBuilder.RenameTable(
                name: "RiskAnalyses",
                newName: "RiskAnalize");

            migrationBuilder.RenameTable(
                name: "ProcessSteps",
                newName: "FlwProcessBox");

            migrationBuilder.RenameTable(
                name: "ProcessPeriods",
                newName: "ProcessDorehHdr");

            migrationBuilder.RenameTable(
                name: "Probabilities",
                newName: "Probability");

            migrationBuilder.RenameTable(
                name: "OperationLogs",
                newName: "OperationLog");

            migrationBuilder.RenameTable(
                name: "JobHazards",
                newName: "JobHazardsHdr");

            migrationBuilder.RenameTable(
                name: "JobHazardPeriods",
                newName: "JobHazardsPeriod");

            migrationBuilder.RenameTable(
                name: "JobHazardFactors",
                newName: "JobHazardsAgent");

            migrationBuilder.RenameTable(
                name: "JobHazardAnalyses",
                newName: "JobHazardsAnalize");

            migrationBuilder.RenameTable(
                name: "InternalRiskTypes",
                newName: "RiskTypeInside");

            migrationBuilder.RenameTable(
                name: "Intensities",
                newName: "Intensity");

            migrationBuilder.RenameTable(
                name: "ImportLayouts",
                newName: "HdrStructure");

            migrationBuilder.RenameTable(
                name: "ImportFields",
                newName: "DtlStructure");

            migrationBuilder.RenameTable(
                name: "ImpactScopes",
                newName: "AffectDomain");

            migrationBuilder.RenameTable(
                name: "Impacts",
                newName: "Impact");

            migrationBuilder.RenameTable(
                name: "IdentificationManagementComments",
                newName: "IdentityComManage");

            migrationBuilder.RenameTable(
                name: "IdentificationControlComments",
                newName: "IdentityComControl");

            migrationBuilder.RenameTable(
                name: "HazardTypes",
                newName: "HazarsType");

            migrationBuilder.RenameTable(
                name: "FormDefinitions",
                newName: "TblForms");

            migrationBuilder.RenameTable(
                name: "EnvironmentalTemplateUnits",
                newName: "EnvTemplateOffice");

            migrationBuilder.RenameTable(
                name: "EnvironmentalTemplateAspects",
                newName: "EnvTemplateFeature");

            migrationBuilder.RenameTable(
                name: "EnvironmentalTemplateActivities",
                newName: "EnvTemplateActivity");

            migrationBuilder.RenameTable(
                name: "EnvironmentalParameters",
                newName: "ParameterFeatureEffects");

            migrationBuilder.RenameTable(
                name: "EnvironmentalMeasurements",
                newName: "QFeatureEffects");

            migrationBuilder.RenameTable(
                name: "EnvironmentalEffects",
                newName: "EnvEffects");

            migrationBuilder.RenameTable(
                name: "EnvironmentalEffectLinks",
                newName: "EnvEffectsList");

            migrationBuilder.RenameTable(
                name: "EnvironmentalAssessments",
                newName: "EnvFeatureAndEffectsHdr");

            migrationBuilder.RenameTable(
                name: "EnvironmentalAssessmentDetails",
                newName: "EnvFeatureAndEffectsDtl");

            migrationBuilder.RenameTable(
                name: "EnvironmentalAspects",
                newName: "EnvFeature");

            migrationBuilder.RenameTable(
                name: "EnvironmentalAspectDefaults",
                newName: "EnvFeatureDefault");

            migrationBuilder.RenameTable(
                name: "EnvironmentalActivities",
                newName: "EnvActivity");

            migrationBuilder.RenameTable(
                name: "Durations",
                newName: "Durance");

            migrationBuilder.RenameTable(
                name: "DominoEffects",
                newName: "DominoAffect");

            migrationBuilder.RenameTable(
                name: "ControlHeaders",
                newName: "ControlHdr");

            migrationBuilder.RenameTable(
                name: "ControlDetails",
                newName: "ControlDtl");

            migrationBuilder.RenameTable(
                name: "Consequences",
                newName: "Consequence");

            migrationBuilder.RenameTable(
                name: "Complexities",
                newName: "Complexity");

            migrationBuilder.RenameTable(
                name: "Compatibilities",
                newName: "Compatibility");

            migrationBuilder.RenameTable(
                name: "Approaches",
                newName: "Approach");

            migrationBuilder.RenameColumn(
                name: "Time",
                table: "WorkFlow",
                newName: "WorkFlow_Time");

            migrationBuilder.RenameColumn(
                name: "SendType",
                table: "WorkFlow",
                newName: "WorkFlow_TypeSend");

            migrationBuilder.RenameColumn(
                name: "ReceivedTime",
                table: "WorkFlow",
                newName: "WorkFlow_GetTime");

            migrationBuilder.RenameColumn(
                name: "ReceivedDate",
                table: "WorkFlow",
                newName: "WorkFlow_GetDate");

            migrationBuilder.RenameColumn(
                name: "ProcessStepId",
                table: "WorkFlow",
                newName: "FlwProcessBox_Fkey");

            migrationBuilder.RenameColumn(
                name: "MasterId",
                table: "WorkFlow",
                newName: "TblMaster_Fkey");

            migrationBuilder.RenameColumn(
                name: "IsRead",
                table: "WorkFlow",
                newName: "WorkFlow_IsRead");

            migrationBuilder.RenameColumn(
                name: "FormDefinitionId",
                table: "WorkFlow",
                newName: "TblForms_Fkey");

            migrationBuilder.RenameColumn(
                name: "DetailId",
                table: "WorkFlow",
                newName: "TblDetail_Fkey");

            migrationBuilder.RenameColumn(
                name: "Date",
                table: "WorkFlow",
                newName: "WorkFlow_Date");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "WorkFlow",
                newName: "WorkFlow_Pkey");

            migrationBuilder.RenameIndex(
                name: "IX_Workflows_PositionGuid_ProcessStepId",
                table: "WorkFlow",
                newName: "IX_WorkFlow_PositionGuid_FlwProcessBox_Fkey");

            migrationBuilder.RenameIndex(
                name: "IX_Workflows_PositionGuid_LegacyId",
                table: "WorkFlow",
                newName: "IX_WorkFlow_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_Workflows_PositionGuid_FormDefinitionId",
                table: "WorkFlow",
                newName: "IX_WorkFlow_PositionGuid_TblForms_Fkey");

            migrationBuilder.RenameIndex(
                name: "IX_Workflows_Guid",
                table: "WorkFlow",
                newName: "IX_WorkFlow_Guid");

            migrationBuilder.RenameColumn(
                name: "StrategyImpactItemId",
                table: "VentureStrategyImpact",
                newName: "ImpactItemId");

            migrationBuilder.RenameColumn(
                name: "RiskStrategyId",
                table: "VentureStrategyImpact",
                newName: "StrategyId");

            migrationBuilder.RenameIndex(
                name: "IX_VentureStrategyImpacts_PositionGuid_VentureId",
                table: "VentureStrategyImpact",
                newName: "IX_VentureStrategyImpact_PositionGuid_VentureId");

            migrationBuilder.RenameIndex(
                name: "IX_VentureStrategyImpacts_PositionGuid_StrategyImpactItemId",
                table: "VentureStrategyImpact",
                newName: "IX_VentureStrategyImpact_PositionGuid_ImpactItemId");

            migrationBuilder.RenameIndex(
                name: "IX_VentureStrategyImpacts_PositionGuid_RiskStrategyId",
                table: "VentureStrategyImpact",
                newName: "IX_VentureStrategyImpact_PositionGuid_StrategyId");

            migrationBuilder.RenameIndex(
                name: "IX_VentureStrategyImpacts_PositionGuid_LegacyId",
                table: "VentureStrategyImpact",
                newName: "IX_VentureStrategyImpact_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_VentureStrategyImpacts_Guid",
                table: "VentureStrategyImpact",
                newName: "IX_VentureStrategyImpact_Guid");

            migrationBuilder.RenameColumn(
                name: "VentureType",
                table: "Venture",
                newName: "Vtype");

            migrationBuilder.RenameColumn(
                name: "VentureResponseId",
                table: "Venture",
                newName: "VentureResponse_Fkey");

            migrationBuilder.RenameColumn(
                name: "SendType",
                table: "Venture",
                newName: "TypeSend");

            migrationBuilder.RenameColumn(
                name: "ProcessStepId",
                table: "Venture",
                newName: "FlwProcessBox_Fkey");

            migrationBuilder.RenameColumn(
                name: "ProcessPeriodId",
                table: "Venture",
                newName: "ProcessDorehHdr_Fkey");

            migrationBuilder.RenameColumn(
                name: "PeriodId",
                table: "Venture",
                newName: "Period_Fkey");

            migrationBuilder.RenameColumn(
                name: "InternalRiskTypeId",
                table: "Venture",
                newName: "RiskTypeInside_Fkey");

            migrationBuilder.RenameColumn(
                name: "ImpactId",
                table: "Venture",
                newName: "Impact_Fkey");

            migrationBuilder.RenameColumn(
                name: "Description",
                table: "Venture",
                newName: "Descript");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Venture",
                newName: "Venture_Pkey");

            migrationBuilder.RenameIndex(
                name: "IX_Ventures_PositionGuid_VentureResponseId",
                table: "Venture",
                newName: "IX_Venture_PositionGuid_VentureResponse_Fkey");

            migrationBuilder.RenameIndex(
                name: "IX_Ventures_PositionGuid_ProcessStepId",
                table: "Venture",
                newName: "IX_Venture_PositionGuid_FlwProcessBox_Fkey");

            migrationBuilder.RenameIndex(
                name: "IX_Ventures_PositionGuid_ProcessPeriodId",
                table: "Venture",
                newName: "IX_Venture_PositionGuid_ProcessDorehHdr_Fkey");

            migrationBuilder.RenameIndex(
                name: "IX_Ventures_PositionGuid_PeriodId",
                table: "Venture",
                newName: "IX_Venture_PositionGuid_Period_Fkey");

            migrationBuilder.RenameIndex(
                name: "IX_Ventures_PositionGuid_LegacyId",
                table: "Venture",
                newName: "IX_Venture_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_Ventures_PositionGuid_InternalRiskTypeId",
                table: "Venture",
                newName: "IX_Venture_PositionGuid_RiskTypeInside_Fkey");

            migrationBuilder.RenameIndex(
                name: "IX_Ventures_PositionGuid_ImpactId",
                table: "Venture",
                newName: "IX_Venture_PositionGuid_Impact_Fkey");

            migrationBuilder.RenameIndex(
                name: "IX_Ventures_Guid",
                table: "Venture",
                newName: "IX_Venture_Guid");

            migrationBuilder.RenameColumn(
                name: "VentureResponsibilityId",
                table: "RelationOfficeVenture",
                newName: "RelationPersVenture_Fkey");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "RelationOfficeVenture",
                newName: "RelationOfficeVenture_Pkey");

            migrationBuilder.RenameIndex(
                name: "IX_VentureResponsibleUnits_PositionGuid_VentureResponsibilityId",
                table: "RelationOfficeVenture",
                newName: "IX_RelationOfficeVenture_PositionGuid_RelationPersVenture_Fkey");

            migrationBuilder.RenameIndex(
                name: "IX_VentureResponsibleUnits_PositionGuid_LegacyId",
                table: "RelationOfficeVenture",
                newName: "IX_RelationOfficeVenture_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_VentureResponsibleUnits_Guid",
                table: "RelationOfficeVenture",
                newName: "IX_RelationOfficeVenture_Guid");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "RelationPersVenture",
                newName: "RelationPersVenture_Pkey");

            migrationBuilder.RenameIndex(
                name: "IX_VentureResponsibilities_PositionGuid_LegacyId",
                table: "RelationPersVenture",
                newName: "IX_RelationPersVenture_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_VentureResponsibilities_Guid",
                table: "RelationPersVenture",
                newName: "IX_RelationPersVenture_Guid");

            migrationBuilder.RenameColumn(
                name: "ResponseType",
                table: "VentureResponse",
                newName: "Response_Type");

            migrationBuilder.RenameColumn(
                name: "ResponseDescription",
                table: "VentureResponse",
                newName: "ResponseDesc");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "VentureResponse",
                newName: "VentureResponse_Pkey");

            migrationBuilder.RenameIndex(
                name: "IX_VentureResponses_PositionGuid_LegacyId",
                table: "VentureResponse",
                newName: "IX_VentureResponse_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_VentureResponses_Guid",
                table: "VentureResponse",
                newName: "IX_VentureResponse_Guid");

            migrationBuilder.RenameColumn(
                name: "RelationName",
                table: "VentureRelation",
                newName: "VRName");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "VentureRelation",
                newName: "VentureRelation_Pkey");

            migrationBuilder.RenameIndex(
                name: "IX_VentureRelations_PositionGuid_LegacyId",
                table: "VentureRelation",
                newName: "IX_VentureRelation_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_VentureRelations_Guid",
                table: "VentureRelation",
                newName: "IX_VentureRelation_Guid");

            migrationBuilder.RenameColumn(
                name: "VentureColumnId",
                table: "Tbl_Probability",
                newName: "VentureColumnNameId");

            migrationBuilder.RenameColumn(
                name: "ProbabilityNumber",
                table: "Tbl_Probability",
                newName: "ProbabilityNo");

            migrationBuilder.RenameColumn(
                name: "ProbabilityDescription",
                table: "Tbl_Probability",
                newName: "ProbabilityDesc");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Tbl_Probability",
                newName: "Probability_Pkey");

            migrationBuilder.RenameIndex(
                name: "IX_VentureProbabilities_PositionGuid_VentureColumnId",
                table: "Tbl_Probability",
                newName: "IX_Tbl_Probability_PositionGuid_VentureColumnNameId");

            migrationBuilder.RenameIndex(
                name: "IX_VentureProbabilities_PositionGuid_LegacyId",
                table: "Tbl_Probability",
                newName: "IX_Tbl_Probability_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_VentureProbabilities_Guid",
                table: "Tbl_Probability",
                newName: "IX_Tbl_Probability_Guid");

            migrationBuilder.RenameColumn(
                name: "VenturePtype",
                table: "VenturePositive",
                newName: "Venture_Ptype");

            migrationBuilder.RenameColumn(
                name: "VentureId",
                table: "VenturePositive",
                newName: "Venture_Fkey");

            migrationBuilder.RenameColumn(
                name: "Description",
                table: "VenturePositive",
                newName: "VenturePositive_Desc");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "VenturePositive",
                newName: "VenturePositive_Pkey");

            migrationBuilder.RenameIndex(
                name: "IX_VenturePositiveFactors_PositionGuid_VentureId",
                table: "VenturePositive",
                newName: "IX_VenturePositive_PositionGuid_Venture_Fkey");

            migrationBuilder.RenameIndex(
                name: "IX_VenturePositiveFactors_PositionGuid_PositiveRiskTypeInsideId",
                table: "VenturePositive",
                newName: "IX_VenturePositive_PositionGuid_PositiveRiskTypeInsideId");

            migrationBuilder.RenameIndex(
                name: "IX_VenturePositiveFactors_PositionGuid_LegacyId",
                table: "VenturePositive",
                newName: "IX_VenturePositive_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_VenturePositiveFactors_Guid",
                table: "VenturePositive",
                newName: "IX_VenturePositive_Guid");

            migrationBuilder.RenameColumn(
                name: "RelatedId",
                table: "VenturePeriod",
                newName: "VenturePeriod_Fkey");

            migrationBuilder.RenameColumn(
                name: "PeriodDescription",
                table: "VenturePeriod",
                newName: "PeriodDesc");

            migrationBuilder.RenameColumn(
                name: "IsVisible",
                table: "VenturePeriod",
                newName: "IsDisplay");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "VenturePeriod",
                newName: "VenturePeriod_Pkey");

            migrationBuilder.RenameIndex(
                name: "IX_VenturePeriods_PositionGuid_LegacyId",
                table: "VenturePeriod",
                newName: "IX_VenturePeriod_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_VenturePeriods_Guid",
                table: "VenturePeriod",
                newName: "IX_VenturePeriod_Guid");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "VentureMerge",
                newName: "ID");

            migrationBuilder.RenameColumn(
                name: "VentureId",
                table: "VentureMerge",
                newName: "Venture_Fkey");

            migrationBuilder.RenameColumn(
                name: "RelatedId",
                table: "VentureMerge",
                newName: "VentureMerge_Fkey");

            migrationBuilder.RenameColumn(
                name: "LastProcessStepId",
                table: "VentureMerge",
                newName: "lastFlwProcBox_Fkey");

            migrationBuilder.RenameIndex(
                name: "IX_VentureMerges_PositionGuid_VentureId",
                table: "VentureMerge",
                newName: "IX_VentureMerge_PositionGuid_Venture_Fkey");

            migrationBuilder.RenameIndex(
                name: "IX_VentureMerges_PositionGuid_RelatedId",
                table: "VentureMerge",
                newName: "IX_VentureMerge_PositionGuid_VentureMerge_Fkey");

            migrationBuilder.RenameIndex(
                name: "IX_VentureMerges_PositionGuid_LegacyId",
                table: "VentureMerge",
                newName: "IX_VentureMerge_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_VentureMerges_PositionGuid_LastProcessStepId",
                table: "VentureMerge",
                newName: "IX_VentureMerge_PositionGuid_lastFlwProcBox_Fkey");

            migrationBuilder.RenameIndex(
                name: "IX_VentureMerges_Guid",
                table: "VentureMerge",
                newName: "IX_VentureMerge_Guid");

            migrationBuilder.RenameColumn(
                name: "ControlDescription",
                table: "VentureControliType",
                newName: "VentureControli_Desc");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "VentureControliType",
                newName: "VentureControliType_Pkey");

            migrationBuilder.RenameIndex(
                name: "IX_VentureControlTypes_PositionGuid_LegacyId",
                table: "VentureControliType",
                newName: "IX_VentureControliType_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_VentureControlTypes_Guid",
                table: "VentureControliType",
                newName: "IX_VentureControliType_Guid");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "VentureControliState",
                newName: "VentureControliState_Pkey");

            migrationBuilder.RenameIndex(
                name: "IX_VentureControlStatuses_PositionGuid_LegacyId",
                table: "VentureControliState",
                newName: "IX_VentureControliState_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_VentureControlStatuses_Guid",
                table: "VentureControliState",
                newName: "IX_VentureControliState_Guid");

            migrationBuilder.RenameColumn(
                name: "VentureId",
                table: "VentureControli",
                newName: "Venture_Fkey");

            migrationBuilder.RenameColumn(
                name: "VentureControlTypeId",
                table: "VentureControli",
                newName: "VentureControliType_Fkey");

            migrationBuilder.RenameColumn(
                name: "VentureControlStatusId",
                table: "VentureControli",
                newName: "VentureControliState_Fkey");

            migrationBuilder.RenameColumn(
                name: "FormDefinitionId",
                table: "VentureControli",
                newName: "TblFormsId");

            migrationBuilder.RenameColumn(
                name: "DuplicatedId",
                table: "VentureControli",
                newName: "Duplicated_Fkey");

            migrationBuilder.RenameColumn(
                name: "Description",
                table: "VentureControli",
                newName: "VentureControli_Desc");

            migrationBuilder.RenameColumn(
                name: "ControlStatusDescription",
                table: "VentureControli",
                newName: "VentureControliStateDesc");

            migrationBuilder.RenameColumn(
                name: "ActionDate",
                table: "VentureControli",
                newName: "DateAction");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "VentureControli",
                newName: "VentureControli_Pkey");

            migrationBuilder.RenameIndex(
                name: "IX_VentureControls_PositionGuid_VentureId",
                table: "VentureControli",
                newName: "IX_VentureControli_PositionGuid_Venture_Fkey");

            migrationBuilder.RenameIndex(
                name: "IX_VentureControls_PositionGuid_VentureControlTypeId",
                table: "VentureControli",
                newName: "IX_VentureControli_PositionGuid_VentureControliType_Fkey");

            migrationBuilder.RenameIndex(
                name: "IX_VentureControls_PositionGuid_VentureControlStatusId",
                table: "VentureControli",
                newName: "IX_VentureControli_PositionGuid_VentureControliState_Fkey");

            migrationBuilder.RenameIndex(
                name: "IX_VentureControls_PositionGuid_LegacyId",
                table: "VentureControli",
                newName: "IX_VentureControli_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_VentureControls_PositionGuid_FormDefinitionId",
                table: "VentureControli",
                newName: "IX_VentureControli_PositionGuid_TblFormsId");

            migrationBuilder.RenameIndex(
                name: "IX_VentureControls_Guid",
                table: "VentureControli",
                newName: "IX_VentureControli_Guid");

            migrationBuilder.RenameColumn(
                name: "FormDefinitionId",
                table: "VentureColumnName",
                newName: "TblFormsId");

            migrationBuilder.RenameIndex(
                name: "IX_VentureColumns_PositionGuid_LegacyId",
                table: "VentureColumnName",
                newName: "IX_VentureColumnName_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_VentureColumns_PositionGuid_FormDefinitionId",
                table: "VentureColumnName",
                newName: "IX_VentureColumnName_PositionGuid_TblFormsId");

            migrationBuilder.RenameIndex(
                name: "IX_VentureColumns_Guid",
                table: "VentureColumnName",
                newName: "IX_VentureColumnName_Guid");

            migrationBuilder.RenameColumn(
                name: "VentureProbabilityId",
                table: "VentureAnalize",
                newName: "TblProbability_Fkey");

            migrationBuilder.RenameColumn(
                name: "VenturePeriodId",
                table: "VentureAnalize",
                newName: "VenturePeriod_Fkey");

            migrationBuilder.RenameColumn(
                name: "VentureId",
                table: "VentureAnalize",
                newName: "Venture_Fkey");

            migrationBuilder.RenameColumn(
                name: "UrgencyId",
                table: "VentureAnalize",
                newName: "Imediacy_Fkey");

            migrationBuilder.RenameColumn(
                name: "SendType",
                table: "VentureAnalize",
                newName: "TypeSend");

            migrationBuilder.RenameColumn(
                name: "ProcessStepId",
                table: "VentureAnalize",
                newName: "FlwProcessBox_Fkey");

            migrationBuilder.RenameColumn(
                name: "ProcessPeriodId",
                table: "VentureAnalize",
                newName: "ProcessDorehHdr_Fkey");

            migrationBuilder.RenameColumn(
                name: "IntensityId",
                table: "VentureAnalize",
                newName: "Intensity_Fkey");

            migrationBuilder.RenameColumn(
                name: "ImpactScopeId",
                table: "VentureAnalize",
                newName: "AffectDomainId");

            migrationBuilder.RenameColumn(
                name: "ImpactId",
                table: "VentureAnalize",
                newName: "Impact_Fkey");

            migrationBuilder.RenameColumn(
                name: "DurationId",
                table: "VentureAnalize",
                newName: "Durance_Fkey");

            migrationBuilder.RenameColumn(
                name: "DominoEffectId",
                table: "VentureAnalize",
                newName: "DominoAffectId");

            migrationBuilder.RenameColumn(
                name: "ComplexityId",
                table: "VentureAnalize",
                newName: "Complexity_Fkey");

            migrationBuilder.RenameColumn(
                name: "CompatibilityId",
                table: "VentureAnalize",
                newName: "Compatibility_Fkey");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "VentureAnalize",
                newName: "VentureAnalize_Pkey");

            migrationBuilder.RenameIndex(
                name: "IX_VentureAnalyses_PositionGuid_VentureProbabilityId",
                table: "VentureAnalize",
                newName: "IX_VentureAnalize_PositionGuid_TblProbability_Fkey");

            migrationBuilder.RenameIndex(
                name: "IX_VentureAnalyses_PositionGuid_VenturePeriodId",
                table: "VentureAnalize",
                newName: "IX_VentureAnalize_PositionGuid_VenturePeriod_Fkey");

            migrationBuilder.RenameIndex(
                name: "IX_VentureAnalyses_PositionGuid_VentureId",
                table: "VentureAnalize",
                newName: "IX_VentureAnalize_PositionGuid_Venture_Fkey");

            migrationBuilder.RenameIndex(
                name: "IX_VentureAnalyses_PositionGuid_UrgencyId",
                table: "VentureAnalize",
                newName: "IX_VentureAnalize_PositionGuid_Imediacy_Fkey");

            migrationBuilder.RenameIndex(
                name: "IX_VentureAnalyses_PositionGuid_ProcessStepId",
                table: "VentureAnalize",
                newName: "IX_VentureAnalize_PositionGuid_FlwProcessBox_Fkey");

            migrationBuilder.RenameIndex(
                name: "IX_VentureAnalyses_PositionGuid_ProcessPeriodId",
                table: "VentureAnalize",
                newName: "IX_VentureAnalize_PositionGuid_ProcessDorehHdr_Fkey");

            migrationBuilder.RenameIndex(
                name: "IX_VentureAnalyses_PositionGuid_LegacyId",
                table: "VentureAnalize",
                newName: "IX_VentureAnalize_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_VentureAnalyses_PositionGuid_IntensityId",
                table: "VentureAnalize",
                newName: "IX_VentureAnalize_PositionGuid_Intensity_Fkey");

            migrationBuilder.RenameIndex(
                name: "IX_VentureAnalyses_PositionGuid_ImpactScopeId",
                table: "VentureAnalize",
                newName: "IX_VentureAnalize_PositionGuid_AffectDomainId");

            migrationBuilder.RenameIndex(
                name: "IX_VentureAnalyses_PositionGuid_ImpactId",
                table: "VentureAnalize",
                newName: "IX_VentureAnalize_PositionGuid_Impact_Fkey");

            migrationBuilder.RenameIndex(
                name: "IX_VentureAnalyses_PositionGuid_DurationId",
                table: "VentureAnalize",
                newName: "IX_VentureAnalize_PositionGuid_Durance_Fkey");

            migrationBuilder.RenameIndex(
                name: "IX_VentureAnalyses_PositionGuid_DominoEffectId",
                table: "VentureAnalize",
                newName: "IX_VentureAnalize_PositionGuid_DominoAffectId");

            migrationBuilder.RenameIndex(
                name: "IX_VentureAnalyses_PositionGuid_ComplexityId",
                table: "VentureAnalize",
                newName: "IX_VentureAnalize_PositionGuid_Complexity_Fkey");

            migrationBuilder.RenameIndex(
                name: "IX_VentureAnalyses_PositionGuid_CompatibilityId",
                table: "VentureAnalize",
                newName: "IX_VentureAnalize_PositionGuid_Compatibility_Fkey");

            migrationBuilder.RenameIndex(
                name: "IX_VentureAnalyses_Guid",
                table: "VentureAnalize",
                newName: "IX_VentureAnalize_Guid");

            migrationBuilder.RenameColumn(
                name: "VentureId",
                table: "VentureAgent",
                newName: "Venture_Fkey");

            migrationBuilder.RenameColumn(
                name: "Description",
                table: "VentureAgent",
                newName: "VentureAgent_Desc");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "VentureAgent",
                newName: "VentureAgent_Pkey");

            migrationBuilder.RenameIndex(
                name: "IX_VentureAgents_PositionGuid_VentureId",
                table: "VentureAgent",
                newName: "IX_VentureAgent_PositionGuid_Venture_Fkey");

            migrationBuilder.RenameIndex(
                name: "IX_VentureAgents_PositionGuid_LegacyId",
                table: "VentureAgent",
                newName: "IX_VentureAgent_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_VentureAgents_PositionGuid_AgentRiskTypeInsideId",
                table: "VentureAgent",
                newName: "IX_VentureAgent_PositionGuid_AgentRiskTypeInsideId");

            migrationBuilder.RenameIndex(
                name: "IX_VentureAgents_Guid",
                table: "VentureAgent",
                newName: "IX_VentureAgent_Guid");

            migrationBuilder.RenameColumn(
                name: "UrgencyNumber",
                table: "Imediacy",
                newName: "ImediacyNo");

            migrationBuilder.RenameColumn(
                name: "UrgencyDescription",
                table: "Imediacy",
                newName: "ImediacyDesc");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Imediacy",
                newName: "Imediacy_Pkey");

            migrationBuilder.RenameIndex(
                name: "IX_Urgencies_PositionGuid_LegacyId",
                table: "Imediacy",
                newName: "IX_Imediacy_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_Urgencies_Guid",
                table: "Imediacy",
                newName: "IX_Imediacy_Guid");

            migrationBuilder.RenameIndex(
                name: "IX_StrategyImpactItems_PositionGuid_LegacyId",
                table: "StraImpactItem",
                newName: "IX_StraImpactItem_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_StrategyImpactItems_Guid",
                table: "StraImpactItem",
                newName: "IX_StraImpactItem_Guid");

            migrationBuilder.RenameIndex(
                name: "IX_RiskTypes_PositionGuid_Title",
                table: "RiskType",
                newName: "IX_RiskType_PositionGuid_Title");

            migrationBuilder.RenameIndex(
                name: "IX_RiskTypes_PositionGuid_LegacyId",
                table: "RiskType",
                newName: "IX_RiskType_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_RiskTypes_Guid",
                table: "RiskType",
                newName: "IX_RiskType_Guid");

            migrationBuilder.RenameColumn(
                name: "QSPMScore",
                table: "Strategies",
                newName: "QSPM_Score");

            migrationBuilder.RenameIndex(
                name: "IX_RiskStrategies_PositionGuid_LegacyId",
                table: "Strategies",
                newName: "IX_Strategies_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_RiskStrategies_Guid",
                table: "Strategies",
                newName: "IX_Strategies_Guid");

            migrationBuilder.RenameColumn(
                name: "IsFormIdentity",
                table: "ForceRisk",
                newName: "ForceRisk_IsFormIdentity");

            migrationBuilder.RenameColumn(
                name: "Description",
                table: "ForceRisk",
                newName: "ForceRisk_Desc");

            migrationBuilder.RenameColumn(
                name: "ApproachId",
                table: "ForceRisk",
                newName: "Approach_Fkey");

            migrationBuilder.RenameColumn(
                name: "Abbreviation",
                table: "ForceRisk",
                newName: "ForceRisk_Abbreviation");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "ForceRisk",
                newName: "ForceRisk_Pkey");

            migrationBuilder.RenameIndex(
                name: "IX_RiskSeverities_PositionGuid_LegacyId",
                table: "ForceRisk",
                newName: "IX_ForceRisk_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_RiskSeverities_PositionGuid_ApproachId",
                table: "ForceRisk",
                newName: "IX_ForceRisk_PositionGuid_Approach_Fkey");

            migrationBuilder.RenameIndex(
                name: "IX_RiskSeverities_Guid",
                table: "ForceRisk",
                newName: "IX_ForceRisk_Guid");

            migrationBuilder.RenameColumn(
                name: "TimeRisk",
                table: "RiskMain",
                newName: "RiskMain_TimeRisk");

            migrationBuilder.RenameColumn(
                name: "ThirdConsequence",
                table: "RiskMain",
                newName: "RiskMain_Payamad3");

            migrationBuilder.RenameColumn(
                name: "SecondConsequence",
                table: "RiskMain",
                newName: "RiskMain_Payamad2");

            migrationBuilder.RenameColumn(
                name: "RiskTypeId",
                table: "RiskMain",
                newName: "RiskType_Fkey");

            migrationBuilder.RenameColumn(
                name: "RiskAssessmentFormId",
                table: "RiskMain",
                newName: "RiskForms_Fkey");

            migrationBuilder.RenameColumn(
                name: "ProcessType",
                table: "RiskMain",
                newName: "RiskMain_pType");

            migrationBuilder.RenameColumn(
                name: "LocationType",
                table: "RiskMain",
                newName: "RiskMain_LocationType");

            migrationBuilder.RenameColumn(
                name: "InternalRiskTypeId",
                table: "RiskMain",
                newName: "RiskTypeInside_Fkey");

            migrationBuilder.RenameColumn(
                name: "Identity",
                table: "RiskMain",
                newName: "RiskMain_Identity");

            migrationBuilder.RenameColumn(
                name: "GroupDescription",
                table: "RiskMain",
                newName: "RiskMain_GroupDesc");

            migrationBuilder.RenameColumn(
                name: "FirstConsequence",
                table: "RiskMain",
                newName: "RiskMain_Payamad1");

            migrationBuilder.RenameColumn(
                name: "Description",
                table: "RiskMain",
                newName: "RiskMain_Desc");

            migrationBuilder.RenameColumn(
                name: "Date",
                table: "RiskMain",
                newName: "RiskMain_Date");

            migrationBuilder.RenameColumn(
                name: "Comment",
                table: "RiskMain",
                newName: "RiskMain_Comment");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "RiskMain",
                newName: "RiskMain_Pkey");

            migrationBuilder.RenameIndex(
                name: "IX_RiskRecords_PositionGuid_RiskTypeId",
                table: "RiskMain",
                newName: "IX_RiskMain_PositionGuid_RiskType_Fkey");

            migrationBuilder.RenameIndex(
                name: "IX_RiskRecords_PositionGuid_RiskAssessmentFormId",
                table: "RiskMain",
                newName: "IX_RiskMain_PositionGuid_RiskForms_Fkey");

            migrationBuilder.RenameIndex(
                name: "IX_RiskRecords_PositionGuid_LegacyId",
                table: "RiskMain",
                newName: "IX_RiskMain_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_RiskRecords_PositionGuid_InternalRiskTypeId",
                table: "RiskMain",
                newName: "IX_RiskMain_PositionGuid_RiskTypeInside_Fkey");

            migrationBuilder.RenameIndex(
                name: "IX_RiskRecords_Guid",
                table: "RiskMain",
                newName: "IX_RiskMain_Guid");

            migrationBuilder.RenameColumn(
                name: "State",
                table: "RiskActions",
                newName: "RiskActions_State");

            migrationBuilder.RenameColumn(
                name: "RiskDetailId",
                table: "RiskActions",
                newName: "RiskDtl_Fkey");

            migrationBuilder.RenameColumn(
                name: "Description",
                table: "RiskActions",
                newName: "RiskActions_Desc");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "RiskActions",
                newName: "RiskActions_Pkey");

            migrationBuilder.RenameIndex(
                name: "IX_RiskMitigationActions_PositionGuid_RiskDetailId",
                table: "RiskActions",
                newName: "IX_RiskActions_PositionGuid_RiskDtl_Fkey");

            migrationBuilder.RenameIndex(
                name: "IX_RiskMitigationActions_PositionGuid_LegacyId",
                table: "RiskActions",
                newName: "IX_RiskActions_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_RiskMitigationActions_Guid",
                table: "RiskActions",
                newName: "IX_RiskActions_Guid");

            migrationBuilder.RenameColumn(
                name: "TimeRisk",
                table: "IdentityHdr",
                newName: "IdentityHdr_TimeRisk");

            migrationBuilder.RenameColumn(
                name: "RiskHeaderId",
                table: "IdentityHdr",
                newName: "RiskHdr_Fkey");

            migrationBuilder.RenameColumn(
                name: "RiskDetailId",
                table: "IdentityHdr",
                newName: "RiskDtl_Fkey");

            migrationBuilder.RenameColumn(
                name: "LocationType",
                table: "IdentityHdr",
                newName: "IdentityHdr_LocationType");

            migrationBuilder.RenameColumn(
                name: "InternalRiskTypeIds",
                table: "IdentityHdr",
                newName: "RiskTypeInside_ListFkey");

            migrationBuilder.RenameColumn(
                name: "InternalRiskTypeId",
                table: "IdentityHdr",
                newName: "RiskTypeInside_Fkey");

            migrationBuilder.RenameColumn(
                name: "InternalRiskApproachIds",
                table: "IdentityHdr",
                newName: "RiskTypeInside_ListRoykardFkey");

            migrationBuilder.RenameColumn(
                name: "Identity",
                table: "IdentityHdr",
                newName: "IdentityHdr_Identity");

            migrationBuilder.RenameColumn(
                name: "Date",
                table: "IdentityHdr",
                newName: "IdentityHdr_Date");

            migrationBuilder.RenameColumn(
                name: "Comment",
                table: "IdentityHdr",
                newName: "IdentityHdr_Comment");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "IdentityHdr",
                newName: "IdentityHdr_Pkey");

            migrationBuilder.RenameIndex(
                name: "IX_RiskIdentifications_PositionGuid_RiskHeaderId",
                table: "IdentityHdr",
                newName: "IX_IdentityHdr_PositionGuid_RiskHdr_Fkey");

            migrationBuilder.RenameIndex(
                name: "IX_RiskIdentifications_PositionGuid_RiskDetailId",
                table: "IdentityHdr",
                newName: "IX_IdentityHdr_PositionGuid_RiskDtl_Fkey");

            migrationBuilder.RenameIndex(
                name: "IX_RiskIdentifications_PositionGuid_LegacyId",
                table: "IdentityHdr",
                newName: "IX_IdentityHdr_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_RiskIdentifications_PositionGuid_InternalRiskTypeId",
                table: "IdentityHdr",
                newName: "IX_IdentityHdr_PositionGuid_RiskTypeInside_Fkey");

            migrationBuilder.RenameIndex(
                name: "IX_RiskIdentifications_Guid",
                table: "IdentityHdr",
                newName: "IX_IdentityHdr_Guid");

            migrationBuilder.RenameColumn(
                name: "RiskAssessmentFormId",
                table: "RiskHdr",
                newName: "RiskForms_Fkey");

            migrationBuilder.RenameColumn(
                name: "ProcessStepId",
                table: "RiskHdr",
                newName: "FlwProcessBox_Fkey");

            migrationBuilder.RenameColumn(
                name: "ProcessPeriodId",
                table: "RiskHdr",
                newName: "ProcessDorehHdr_Fkey");

            migrationBuilder.RenameColumn(
                name: "Number",
                table: "RiskHdr",
                newName: "RiskHdr_No");

            migrationBuilder.RenameColumn(
                name: "ExternalFormHeaderId",
                table: "RiskHdr",
                newName: "FormHdrOuter_Fkey");

            migrationBuilder.RenameColumn(
                name: "Date",
                table: "RiskHdr",
                newName: "RiskHdr_Date");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "RiskHdr",
                newName: "RiskHdr_Pkey");

            migrationBuilder.RenameIndex(
                name: "IX_RiskHeaders_PositionGuid_RiskAssessmentFormId",
                table: "RiskHdr",
                newName: "IX_RiskHdr_PositionGuid_RiskForms_Fkey");

            migrationBuilder.RenameIndex(
                name: "IX_RiskHeaders_PositionGuid_ProcessStepId",
                table: "RiskHdr",
                newName: "IX_RiskHdr_PositionGuid_FlwProcessBox_Fkey");

            migrationBuilder.RenameIndex(
                name: "IX_RiskHeaders_PositionGuid_ProcessPeriodId",
                table: "RiskHdr",
                newName: "IX_RiskHdr_PositionGuid_ProcessDorehHdr_Fkey");

            migrationBuilder.RenameIndex(
                name: "IX_RiskHeaders_PositionGuid_LegacyId",
                table: "RiskHdr",
                newName: "IX_RiskHdr_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_RiskHeaders_Guid",
                table: "RiskHdr",
                newName: "IX_RiskHdr_Guid");

            migrationBuilder.RenameColumn(
                name: "RiskSeverityId",
                table: "GradeRisk",
                newName: "ForceRisk_Fkey");

            migrationBuilder.RenameColumn(
                name: "ProbabilityId",
                table: "GradeRisk",
                newName: "Probability_Fkey");

            migrationBuilder.RenameColumn(
                name: "ConsequenceId",
                table: "GradeRisk",
                newName: "Consequence_Fkey");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "GradeRisk",
                newName: "GradeRisk_Pkey");

            migrationBuilder.RenameIndex(
                name: "IX_RiskGrades_PositionGuid_RiskSeverityId",
                table: "GradeRisk",
                newName: "IX_GradeRisk_PositionGuid_ForceRisk_Fkey");

            migrationBuilder.RenameIndex(
                name: "IX_RiskGrades_PositionGuid_LegacyId",
                table: "GradeRisk",
                newName: "IX_GradeRisk_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_RiskGrades_PositionGuid_ConsequenceId",
                table: "GradeRisk",
                newName: "IX_GradeRisk_PositionGuid_Consequence_Fkey");

            migrationBuilder.RenameIndex(
                name: "IX_RiskGrades_Guid",
                table: "GradeRisk",
                newName: "IX_GradeRisk_Guid");

            migrationBuilder.RenameColumn(
                name: "RiskAssessmentFormId",
                table: "AccessRiskForms",
                newName: "RiskForms_Fkey");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "AccessRiskForms",
                newName: "AccessRiskForms_Pkey");

            migrationBuilder.RenameIndex(
                name: "IX_RiskFormPermissions_PositionGuid_LegacyId",
                table: "AccessRiskForms",
                newName: "IX_AccessRiskForms_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_RiskFormPermissions_Guid",
                table: "AccessRiskForms",
                newName: "IX_AccessRiskForms_Guid");

            migrationBuilder.RenameColumn(
                name: "RiskTypeId",
                table: "RiskDtl",
                newName: "RiskType_Fkey");

            migrationBuilder.RenameColumn(
                name: "RiskHeaderId",
                table: "RiskDtl",
                newName: "RiskHdr_Fkey");

            migrationBuilder.RenameColumn(
                name: "ProbabilityId",
                table: "RiskDtl",
                newName: "Probability_Fkey");

            migrationBuilder.RenameColumn(
                name: "ExternalFormId",
                table: "RiskDtl",
                newName: "FormOuter_Fkey");

            migrationBuilder.RenameColumn(
                name: "Description",
                table: "RiskDtl",
                newName: "RiskDtl_Desc");

            migrationBuilder.RenameColumn(
                name: "ConsequenceId",
                table: "RiskDtl",
                newName: "Consequence_Fkey");

            migrationBuilder.RenameColumn(
                name: "ApproachIds",
                table: "RiskDtl",
                newName: "Approach_ListFkey");

            migrationBuilder.RenameColumn(
                name: "AmelType",
                table: "RiskDtl",
                newName: "RiskDtl_AmelType");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "RiskDtl",
                newName: "RiskDtl_Pkey");

            migrationBuilder.RenameIndex(
                name: "IX_RiskDetails_PositionGuid_RiskTypeId",
                table: "RiskDtl",
                newName: "IX_RiskDtl_PositionGuid_RiskType_Fkey");

            migrationBuilder.RenameIndex(
                name: "IX_RiskDetails_PositionGuid_RiskHeaderId",
                table: "RiskDtl",
                newName: "IX_RiskDtl_PositionGuid_RiskHdr_Fkey");

            migrationBuilder.RenameIndex(
                name: "IX_RiskDetails_PositionGuid_ProbabilityId",
                table: "RiskDtl",
                newName: "IX_RiskDtl_PositionGuid_Probability_Fkey");

            migrationBuilder.RenameIndex(
                name: "IX_RiskDetails_PositionGuid_LegacyId",
                table: "RiskDtl",
                newName: "IX_RiskDtl_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_RiskDetails_PositionGuid_ConsequenceId",
                table: "RiskDtl",
                newName: "IX_RiskDtl_PositionGuid_Consequence_Fkey");

            migrationBuilder.RenameIndex(
                name: "IX_RiskDetails_Guid",
                table: "RiskDtl",
                newName: "IX_RiskDtl_Guid");

            migrationBuilder.RenameColumn(
                name: "RiskHeaderId",
                table: "TblConvertRisk",
                newName: "RiskHdr_Fkey");

            migrationBuilder.RenameColumn(
                name: "PriorMitigationActions",
                table: "TblConvertRisk",
                newName: "RiskActionsPerior");

            migrationBuilder.RenameColumn(
                name: "MitigationActions",
                table: "TblConvertRisk",
                newName: "RiskActions");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "TblConvertRisk",
                newName: "TblConvertRisk_Pkey");

            migrationBuilder.RenameIndex(
                name: "IX_RiskConversions_PositionGuid_RiskHeaderId",
                table: "TblConvertRisk",
                newName: "IX_TblConvertRisk_PositionGuid_RiskHdr_Fkey");

            migrationBuilder.RenameIndex(
                name: "IX_RiskConversions_PositionGuid_LegacyId",
                table: "TblConvertRisk",
                newName: "IX_TblConvertRisk_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_RiskConversions_Guid",
                table: "TblConvertRisk",
                newName: "IX_TblConvertRisk_Guid");

            migrationBuilder.RenameColumn(
                name: "RiskRecordId",
                table: "RiskControl",
                newName: "RiskMain_Fkey");

            migrationBuilder.RenameColumn(
                name: "RiskAnalysisId",
                table: "RiskControl",
                newName: "RiskAnalize_Fkey");

            migrationBuilder.RenameColumn(
                name: "ProcessType",
                table: "RiskControl",
                newName: "RiskControl_pType");

            migrationBuilder.RenameColumn(
                name: "MasterId",
                table: "RiskControl",
                newName: "TblMaster_Fkey");

            migrationBuilder.RenameColumn(
                name: "Comment",
                table: "RiskControl",
                newName: "RiskControl_Comment");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "RiskControl",
                newName: "RiskControl_Pkey");

            migrationBuilder.RenameIndex(
                name: "IX_RiskControls_PositionGuid_RiskRecordId",
                table: "RiskControl",
                newName: "IX_RiskControl_PositionGuid_RiskMain_Fkey");

            migrationBuilder.RenameIndex(
                name: "IX_RiskControls_PositionGuid_RiskAnalysisId",
                table: "RiskControl",
                newName: "IX_RiskControl_PositionGuid_RiskAnalize_Fkey");

            migrationBuilder.RenameIndex(
                name: "IX_RiskControls_PositionGuid_LegacyId",
                table: "RiskControl",
                newName: "IX_RiskControl_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_RiskControls_Guid",
                table: "RiskControl",
                newName: "IX_RiskControl_Guid");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "RiskForms",
                newName: "RiskForms_Name");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "RiskForms",
                newName: "RiskForms_Pkey");

            migrationBuilder.RenameIndex(
                name: "IX_RiskAssessmentForms_PositionGuid_LegacyId",
                table: "RiskForms",
                newName: "IX_RiskForms_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_RiskAssessmentForms_Guid",
                table: "RiskForms",
                newName: "IX_RiskForms_Guid");

            migrationBuilder.RenameColumn(
                name: "RiskRecordId",
                table: "RiskAnalizeLog",
                newName: "RiskMain_Fkey");

            migrationBuilder.RenameColumn(
                name: "RiskAnalysisId",
                table: "RiskAnalizeLog",
                newName: "RiskAnalize_Fkey");

            migrationBuilder.RenameColumn(
                name: "ProcessStepId",
                table: "RiskAnalizeLog",
                newName: "FlwProcessBox_Fkey");

            migrationBuilder.RenameColumn(
                name: "ProcessPeriodId",
                table: "RiskAnalizeLog",
                newName: "ProcessDorehHdr_Fkey");

            migrationBuilder.RenameColumn(
                name: "ProbabilityBeforeId",
                table: "RiskAnalizeLog",
                newName: "Probability_BeforeFkey");

            migrationBuilder.RenameColumn(
                name: "PreviousApproachIds",
                table: "RiskAnalizeLog",
                newName: "Approach_BeforeListFkey");

            migrationBuilder.RenameColumn(
                name: "PreviousAnalysisDate",
                table: "RiskAnalizeLog",
                newName: "RiskAnalize_BeforeDate");

            migrationBuilder.RenameColumn(
                name: "NewApproachIds",
                table: "RiskAnalizeLog",
                newName: "Approach_AfterListFkey");

            migrationBuilder.RenameColumn(
                name: "NewAnalysisDate",
                table: "RiskAnalizeLog",
                newName: "RiskAnalize_AfterDate");

            migrationBuilder.RenameColumn(
                name: "Date",
                table: "RiskAnalizeLog",
                newName: "RiskAnalizeLog_Date");

            migrationBuilder.RenameColumn(
                name: "ConsequenceBeforeId",
                table: "RiskAnalizeLog",
                newName: "Consequence_BeforeFkey");

            migrationBuilder.RenameColumn(
                name: "ConsequenceAfterId",
                table: "RiskAnalizeLog",
                newName: "Consequence_AfterFkey");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "RiskAnalizeLog",
                newName: "RiskAnalizeLog_Pkey");

            migrationBuilder.RenameIndex(
                name: "IX_RiskAnalysisLogs_PositionGuid_RiskRecordId",
                table: "RiskAnalizeLog",
                newName: "IX_RiskAnalizeLog_PositionGuid_RiskMain_Fkey");

            migrationBuilder.RenameIndex(
                name: "IX_RiskAnalysisLogs_PositionGuid_RiskAnalysisId",
                table: "RiskAnalizeLog",
                newName: "IX_RiskAnalizeLog_PositionGuid_RiskAnalize_Fkey");

            migrationBuilder.RenameIndex(
                name: "IX_RiskAnalysisLogs_PositionGuid_ProcessStepId",
                table: "RiskAnalizeLog",
                newName: "IX_RiskAnalizeLog_PositionGuid_FlwProcessBox_Fkey");

            migrationBuilder.RenameIndex(
                name: "IX_RiskAnalysisLogs_PositionGuid_ProcessPeriodId",
                table: "RiskAnalizeLog",
                newName: "IX_RiskAnalizeLog_PositionGuid_ProcessDorehHdr_Fkey");

            migrationBuilder.RenameIndex(
                name: "IX_RiskAnalysisLogs_PositionGuid_ProbabilityBeforeId",
                table: "RiskAnalizeLog",
                newName: "IX_RiskAnalizeLog_PositionGuid_Probability_BeforeFkey");

            migrationBuilder.RenameIndex(
                name: "IX_RiskAnalysisLogs_PositionGuid_LegacyId",
                table: "RiskAnalizeLog",
                newName: "IX_RiskAnalizeLog_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_RiskAnalysisLogs_PositionGuid_ConsequenceBeforeId",
                table: "RiskAnalizeLog",
                newName: "IX_RiskAnalizeLog_PositionGuid_Consequence_BeforeFkey");

            migrationBuilder.RenameIndex(
                name: "IX_RiskAnalysisLogs_PositionGuid_ConsequenceAfterId",
                table: "RiskAnalizeLog",
                newName: "IX_RiskAnalizeLog_PositionGuid_Consequence_AfterFkey");

            migrationBuilder.RenameIndex(
                name: "IX_RiskAnalysisLogs_Guid",
                table: "RiskAnalizeLog",
                newName: "IX_RiskAnalizeLog_Guid");

            migrationBuilder.RenameColumn(
                name: "RiskRecordId",
                table: "RiskAnalize",
                newName: "RiskMain_Fkey");

            migrationBuilder.RenameColumn(
                name: "ProcessStepId",
                table: "RiskAnalize",
                newName: "FlwProcessBox_Fkey");

            migrationBuilder.RenameColumn(
                name: "ProcessPeriodId",
                table: "RiskAnalize",
                newName: "ProcessDorehHdr_Fkey");

            migrationBuilder.RenameColumn(
                name: "ProbabilityId",
                table: "RiskAnalize",
                newName: "Probability_Fkey");

            migrationBuilder.RenameColumn(
                name: "Number",
                table: "RiskAnalize",
                newName: "RiskAnalize_No");

            migrationBuilder.RenameColumn(
                name: "Date",
                table: "RiskAnalize",
                newName: "RiskAnalize_Date");

            migrationBuilder.RenameColumn(
                name: "ConsequenceId",
                table: "RiskAnalize",
                newName: "Consequence_Fkey");

            migrationBuilder.RenameColumn(
                name: "ApproachIds",
                table: "RiskAnalize",
                newName: "Approach_ListFkey");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "RiskAnalize",
                newName: "RiskAnalize_Pkey");

            migrationBuilder.RenameIndex(
                name: "IX_RiskAnalyses_PositionGuid_RiskRecordId",
                table: "RiskAnalize",
                newName: "IX_RiskAnalize_PositionGuid_RiskMain_Fkey");

            migrationBuilder.RenameIndex(
                name: "IX_RiskAnalyses_PositionGuid_ProcessStepId",
                table: "RiskAnalize",
                newName: "IX_RiskAnalize_PositionGuid_FlwProcessBox_Fkey");

            migrationBuilder.RenameIndex(
                name: "IX_RiskAnalyses_PositionGuid_ProcessPeriodId",
                table: "RiskAnalize",
                newName: "IX_RiskAnalize_PositionGuid_ProcessDorehHdr_Fkey");

            migrationBuilder.RenameIndex(
                name: "IX_RiskAnalyses_PositionGuid_ProbabilityId",
                table: "RiskAnalize",
                newName: "IX_RiskAnalize_PositionGuid_Probability_Fkey");

            migrationBuilder.RenameIndex(
                name: "IX_RiskAnalyses_PositionGuid_LegacyId",
                table: "RiskAnalize",
                newName: "IX_RiskAnalize_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_RiskAnalyses_PositionGuid_ConsequenceId",
                table: "RiskAnalize",
                newName: "IX_RiskAnalize_PositionGuid_Consequence_Fkey");

            migrationBuilder.RenameIndex(
                name: "IX_RiskAnalyses_Guid",
                table: "RiskAnalize",
                newName: "IX_RiskAnalize_Guid");

            migrationBuilder.RenameColumn(
                name: "SecondDescription",
                table: "FlwProcessBox",
                newName: "FlwProcessBox_Desc2");

            migrationBuilder.RenameColumn(
                name: "FirstDescription",
                table: "FlwProcessBox",
                newName: "FlwProcessBox_Desc1");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "FlwProcessBox",
                newName: "FlwProcessBox_Pkey");

            migrationBuilder.RenameIndex(
                name: "IX_ProcessSteps_PositionGuid_LegacyId",
                table: "FlwProcessBox",
                newName: "IX_FlwProcessBox_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_ProcessSteps_Guid",
                table: "FlwProcessBox",
                newName: "IX_FlwProcessBox_Guid");

            migrationBuilder.RenameColumn(
                name: "FormDefinitionId",
                table: "ProcessDorehHdr",
                newName: "TblForms_Fkey");

            migrationBuilder.RenameColumn(
                name: "Description",
                table: "ProcessDorehHdr",
                newName: "ProcessDorehHdr_Desc");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "ProcessDorehHdr",
                newName: "ProcessDorehHdr_Pkey");

            migrationBuilder.RenameIndex(
                name: "IX_ProcessPeriods_PositionGuid_LegacyId",
                table: "ProcessDorehHdr",
                newName: "IX_ProcessDorehHdr_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_ProcessPeriods_PositionGuid_FormDefinitionId",
                table: "ProcessDorehHdr",
                newName: "IX_ProcessDorehHdr_PositionGuid_TblForms_Fkey");

            migrationBuilder.RenameIndex(
                name: "IX_ProcessPeriods_Guid",
                table: "ProcessDorehHdr",
                newName: "IX_ProcessDorehHdr_Guid");

            migrationBuilder.RenameIndex(
                name: "IX_Probabilities_PositionGuid_LegacyId",
                table: "Probability",
                newName: "IX_Probability_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_Probabilities_PositionGuid_Abbreviation",
                table: "Probability",
                newName: "IX_Probability_PositionGuid_Abbreviation");

            migrationBuilder.RenameIndex(
                name: "IX_Probabilities_Guid",
                table: "Probability",
                newName: "IX_Probability_Guid");

            migrationBuilder.RenameColumn(
                name: "SendType",
                table: "JobHazardsHdr",
                newName: "TypeSend");

            migrationBuilder.RenameColumn(
                name: "ProcessStepId",
                table: "JobHazardsHdr",
                newName: "FlwProcBoxId");

            migrationBuilder.RenameColumn(
                name: "ProcessPeriodId",
                table: "JobHazardsHdr",
                newName: "ProcessDorehHdrId");

            migrationBuilder.RenameColumn(
                name: "JobHazardPeriodId",
                table: "JobHazardsHdr",
                newName: "JobHazardsPeriodId");

            migrationBuilder.RenameColumn(
                name: "HazardTypeId",
                table: "JobHazardsHdr",
                newName: "HazarsTypeId");

            migrationBuilder.RenameIndex(
                name: "IX_JobHazards_PositionGuid_ProcessStepId",
                table: "JobHazardsHdr",
                newName: "IX_JobHazardsHdr_PositionGuid_FlwProcBoxId");

            migrationBuilder.RenameIndex(
                name: "IX_JobHazards_PositionGuid_ProcessPeriodId",
                table: "JobHazardsHdr",
                newName: "IX_JobHazardsHdr_PositionGuid_ProcessDorehHdrId");

            migrationBuilder.RenameIndex(
                name: "IX_JobHazards_PositionGuid_LegacyId",
                table: "JobHazardsHdr",
                newName: "IX_JobHazardsHdr_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_JobHazards_PositionGuid_JobHazardPeriodId",
                table: "JobHazardsHdr",
                newName: "IX_JobHazardsHdr_PositionGuid_JobHazardsPeriodId");

            migrationBuilder.RenameIndex(
                name: "IX_JobHazards_PositionGuid_HazardTypeId",
                table: "JobHazardsHdr",
                newName: "IX_JobHazardsHdr_PositionGuid_HazarsTypeId");

            migrationBuilder.RenameIndex(
                name: "IX_JobHazards_Guid",
                table: "JobHazardsHdr",
                newName: "IX_JobHazardsHdr_Guid");

            migrationBuilder.RenameColumn(
                name: "PeriodDescription",
                table: "JobHazardsPeriod",
                newName: "PeriodDesc");

            migrationBuilder.RenameColumn(
                name: "JobHazardPeriodId",
                table: "JobHazardsPeriod",
                newName: "JobHazardsPeriodId");

            migrationBuilder.RenameColumn(
                name: "IsVisible",
                table: "JobHazardsPeriod",
                newName: "IsDisplay");

            migrationBuilder.RenameIndex(
                name: "IX_JobHazardPeriods_PositionGuid_LegacyId",
                table: "JobHazardsPeriod",
                newName: "IX_JobHazardsPeriod_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_JobHazardPeriods_Guid",
                table: "JobHazardsPeriod",
                newName: "IX_JobHazardsPeriod_Guid");

            migrationBuilder.RenameColumn(
                name: "JobHazardId",
                table: "JobHazardsAgent",
                newName: "JobHazardsHdrId");

            migrationBuilder.RenameIndex(
                name: "IX_JobHazardFactors_PositionGuid_LegacyId",
                table: "JobHazardsAgent",
                newName: "IX_JobHazardsAgent_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_JobHazardFactors_PositionGuid_JobHazardId",
                table: "JobHazardsAgent",
                newName: "IX_JobHazardsAgent_PositionGuid_JobHazardsHdrId");

            migrationBuilder.RenameIndex(
                name: "IX_JobHazardFactors_Guid",
                table: "JobHazardsAgent",
                newName: "IX_JobHazardsAgent_Guid");

            migrationBuilder.RenameColumn(
                name: "VentureProbabilityId",
                table: "JobHazardsAnalize",
                newName: "TblProbabilityId");

            migrationBuilder.RenameColumn(
                name: "SendType",
                table: "JobHazardsAnalize",
                newName: "TypeSend");

            migrationBuilder.RenameColumn(
                name: "JobHazardPeriodId",
                table: "JobHazardsAnalize",
                newName: "JobHazardsPeriodId");

            migrationBuilder.RenameColumn(
                name: "JobHazardId",
                table: "JobHazardsAnalize",
                newName: "JobHazardsHdrId");

            migrationBuilder.RenameIndex(
                name: "IX_JobHazardAnalyses_PositionGuid_VentureProbabilityId",
                table: "JobHazardsAnalize",
                newName: "IX_JobHazardsAnalize_PositionGuid_TblProbabilityId");

            migrationBuilder.RenameIndex(
                name: "IX_JobHazardAnalyses_PositionGuid_LegacyId",
                table: "JobHazardsAnalize",
                newName: "IX_JobHazardsAnalize_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_JobHazardAnalyses_PositionGuid_JobHazardPeriodId",
                table: "JobHazardsAnalize",
                newName: "IX_JobHazardsAnalize_PositionGuid_JobHazardsPeriodId");

            migrationBuilder.RenameIndex(
                name: "IX_JobHazardAnalyses_PositionGuid_JobHazardId",
                table: "JobHazardsAnalize",
                newName: "IX_JobHazardsAnalize_PositionGuid_JobHazardsHdrId");

            migrationBuilder.RenameIndex(
                name: "IX_JobHazardAnalyses_PositionGuid_IntensityId",
                table: "JobHazardsAnalize",
                newName: "IX_JobHazardsAnalize_PositionGuid_IntensityId");

            migrationBuilder.RenameIndex(
                name: "IX_JobHazardAnalyses_Guid",
                table: "JobHazardsAnalize",
                newName: "IX_JobHazardsAnalize_Guid");

            migrationBuilder.RenameColumn(
                name: "Type",
                table: "RiskTypeInside",
                newName: "RiskTypeInside_Type");

            migrationBuilder.RenameColumn(
                name: "Description",
                table: "RiskTypeInside",
                newName: "RiskTypeInside_Desc");

            migrationBuilder.RenameColumn(
                name: "Comment2",
                table: "RiskTypeInside",
                newName: "RiskTypeInside_Comment2");

            migrationBuilder.RenameColumn(
                name: "Comment1",
                table: "RiskTypeInside",
                newName: "RiskTypeInside_Comment1");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "RiskTypeInside",
                newName: "RiskTypeInside_Pkey");

            migrationBuilder.RenameIndex(
                name: "IX_InternalRiskTypes_PositionGuid_LegacyId",
                table: "RiskTypeInside",
                newName: "IX_RiskTypeInside_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_InternalRiskTypes_Guid",
                table: "RiskTypeInside",
                newName: "IX_RiskTypeInside_Guid");

            migrationBuilder.RenameColumn(
                name: "VentureColumnId",
                table: "Intensity",
                newName: "VentureColumnNameId");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Intensity",
                newName: "Intensity_Pkey");

            migrationBuilder.RenameIndex(
                name: "IX_Intensities_PositionGuid_VentureColumnId",
                table: "Intensity",
                newName: "IX_Intensity_PositionGuid_VentureColumnNameId");

            migrationBuilder.RenameIndex(
                name: "IX_Intensities_PositionGuid_LegacyId",
                table: "Intensity",
                newName: "IX_Intensity_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_Intensities_Guid",
                table: "Intensity",
                newName: "IX_Intensity_Guid");

            migrationBuilder.RenameColumn(
                name: "Separator",
                table: "HdrStructure",
                newName: "HdrStructure_Seprator");

            migrationBuilder.RenameColumn(
                name: "FileType",
                table: "HdrStructure",
                newName: "HdrStructure_FileType");

            migrationBuilder.RenameColumn(
                name: "Description",
                table: "HdrStructure",
                newName: "HdrStructure_Desc");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "HdrStructure",
                newName: "HdrStructure_Pkey");

            migrationBuilder.RenameIndex(
                name: "IX_ImportLayouts_PositionGuid_LegacyId",
                table: "HdrStructure",
                newName: "IX_HdrStructure_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_ImportLayouts_Guid",
                table: "HdrStructure",
                newName: "IX_HdrStructure_Guid");

            migrationBuilder.RenameColumn(
                name: "StartIndex",
                table: "DtlStructure",
                newName: "DtlStructure_StartIndex");

            migrationBuilder.RenameColumn(
                name: "RowNumber",
                table: "DtlStructure",
                newName: "DtlStructure_Radif");

            migrationBuilder.RenameColumn(
                name: "LName",
                table: "DtlStructure",
                newName: "DtlStructure_LName");

            migrationBuilder.RenameColumn(
                name: "ImportLayoutId",
                table: "DtlStructure",
                newName: "HdrStructure_Fkey");

            migrationBuilder.RenameColumn(
                name: "FieldType",
                table: "DtlStructure",
                newName: "DtlStructure_FldType");

            migrationBuilder.RenameColumn(
                name: "FName",
                table: "DtlStructure",
                newName: "DtlStructure_FName");

            migrationBuilder.RenameColumn(
                name: "ColumnNumber",
                table: "DtlStructure",
                newName: "DtlStructure_ColNo");

            migrationBuilder.RenameColumn(
                name: "CharacterCount",
                table: "DtlStructure",
                newName: "DtlStructure_CharCount");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "DtlStructure",
                newName: "DtlStructure_Pkey");

            migrationBuilder.RenameIndex(
                name: "IX_ImportFields_PositionGuid_LegacyId",
                table: "DtlStructure",
                newName: "IX_DtlStructure_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_ImportFields_PositionGuid_ImportLayoutId",
                table: "DtlStructure",
                newName: "IX_DtlStructure_PositionGuid_HdrStructure_Fkey");

            migrationBuilder.RenameIndex(
                name: "IX_ImportFields_Guid",
                table: "DtlStructure",
                newName: "IX_DtlStructure_Guid");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "AffectDomain",
                newName: "AffectDomainId");

            migrationBuilder.RenameIndex(
                name: "IX_ImpactScopes_PositionGuid_LegacyId",
                table: "AffectDomain",
                newName: "IX_AffectDomain_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_ImpactScopes_Guid",
                table: "AffectDomain",
                newName: "IX_AffectDomain_Guid");

            migrationBuilder.RenameColumn(
                name: "Description",
                table: "Impact",
                newName: "Impact_Desc");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Impact",
                newName: "Impact_Pkey");

            migrationBuilder.RenameIndex(
                name: "IX_Impacts_PositionGuid_LegacyId",
                table: "Impact",
                newName: "IX_Impact_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_Impacts_Guid",
                table: "Impact",
                newName: "IX_Impact_Guid");

            migrationBuilder.RenameColumn(
                name: "RiskIdentificationId",
                table: "IdentityComManage",
                newName: "IdentityHdr_Fkey");

            migrationBuilder.RenameColumn(
                name: "Description",
                table: "IdentityComManage",
                newName: "IdentityComManage_Desc");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "IdentityComManage",
                newName: "IdentityComManage_Pkey");

            migrationBuilder.RenameIndex(
                name: "IX_IdentificationManagementComments_PositionGuid_RiskIdentificationId",
                table: "IdentityComManage",
                newName: "IX_IdentityComManage_PositionGuid_IdentityHdr_Fkey");

            migrationBuilder.RenameIndex(
                name: "IX_IdentificationManagementComments_PositionGuid_LegacyId",
                table: "IdentityComManage",
                newName: "IX_IdentityComManage_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_IdentificationManagementComments_Guid",
                table: "IdentityComManage",
                newName: "IX_IdentityComManage_Guid");

            migrationBuilder.RenameColumn(
                name: "RiskIdentificationId",
                table: "IdentityComControl",
                newName: "IdentityHdr_Fkey");

            migrationBuilder.RenameColumn(
                name: "Description",
                table: "IdentityComControl",
                newName: "IdentityComControl_Desc");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "IdentityComControl",
                newName: "IdentityComControl_Pkey");

            migrationBuilder.RenameIndex(
                name: "IX_IdentificationControlComments_PositionGuid_RiskIdentificationId",
                table: "IdentityComControl",
                newName: "IX_IdentityComControl_PositionGuid_IdentityHdr_Fkey");

            migrationBuilder.RenameIndex(
                name: "IX_IdentificationControlComments_PositionGuid_LegacyId",
                table: "IdentityComControl",
                newName: "IX_IdentityComControl_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_IdentificationControlComments_Guid",
                table: "IdentityComControl",
                newName: "IX_IdentityComControl_Guid");

            migrationBuilder.RenameIndex(
                name: "IX_HazardTypes_PositionGuid_LegacyId",
                table: "HazarsType",
                newName: "IX_HazarsType_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_HazardTypes_Guid",
                table: "HazarsType",
                newName: "IX_HazarsType_Guid");

            migrationBuilder.RenameColumn(
                name: "Description",
                table: "TblForms",
                newName: "TblForms_Desc");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "TblForms",
                newName: "TblForms_Pkey");

            migrationBuilder.RenameIndex(
                name: "IX_FormDefinitions_PositionGuid_LegacyId",
                table: "TblForms",
                newName: "IX_TblForms_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_FormDefinitions_Guid",
                table: "TblForms",
                newName: "IX_TblForms_Guid");

            migrationBuilder.RenameColumn(
                name: "ProcessType",
                table: "EnvTemplateOffice",
                newName: "EnvTemplateOffice_Ptype");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "EnvTemplateOffice",
                newName: "EnvTemplateOffice_Pkey");

            migrationBuilder.RenameIndex(
                name: "IX_EnvironmentalTemplateUnits_PositionGuid_LegacyId",
                table: "EnvTemplateOffice",
                newName: "IX_EnvTemplateOffice_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_EnvironmentalTemplateUnits_Guid",
                table: "EnvTemplateOffice",
                newName: "IX_EnvTemplateOffice_Guid");

            migrationBuilder.RenameColumn(
                name: "TableId",
                table: "EnvTemplateFeature",
                newName: "Table_Fkey");

            migrationBuilder.RenameColumn(
                name: "ProcessType",
                table: "EnvTemplateFeature",
                newName: "EnvTemplateFeature_pType");

            migrationBuilder.RenameColumn(
                name: "EnvironmentalTemplateActivityId",
                table: "EnvTemplateFeature",
                newName: "EnvTemplateActivity_Fkey");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "EnvTemplateFeature",
                newName: "EnvTemplateFeature_Pkey");

            migrationBuilder.RenameIndex(
                name: "IX_EnvironmentalTemplateAspects_PositionGuid_LegacyId",
                table: "EnvTemplateFeature",
                newName: "IX_EnvTemplateFeature_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_EnvironmentalTemplateAspects_PositionGuid_EnvironmentalTemplateActivityId",
                table: "EnvTemplateFeature",
                newName: "IX_EnvTemplateFeature_PositionGuid_EnvTemplateActivity_Fkey");

            migrationBuilder.RenameIndex(
                name: "IX_EnvironmentalTemplateAspects_Guid",
                table: "EnvTemplateFeature",
                newName: "IX_EnvTemplateFeature_Guid");

            migrationBuilder.RenameColumn(
                name: "EnvironmentalTemplateUnitId",
                table: "EnvTemplateActivity",
                newName: "EnvTemplateOffice_Fkey");

            migrationBuilder.RenameColumn(
                name: "EnvironmentalActivityId",
                table: "EnvTemplateActivity",
                newName: "EnvActivity_Fkey");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "EnvTemplateActivity",
                newName: "EnvTemplateActivity_Pkey");

            migrationBuilder.RenameIndex(
                name: "IX_EnvironmentalTemplateActivities_PositionGuid_LegacyId",
                table: "EnvTemplateActivity",
                newName: "IX_EnvTemplateActivity_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_EnvironmentalTemplateActivities_PositionGuid_EnvironmentalTemplateUnitId",
                table: "EnvTemplateActivity",
                newName: "IX_EnvTemplateActivity_PositionGuid_EnvTemplateOffice_Fkey");

            migrationBuilder.RenameIndex(
                name: "IX_EnvironmentalTemplateActivities_PositionGuid_EnvironmentalActivityId",
                table: "EnvTemplateActivity",
                newName: "IX_EnvTemplateActivity_PositionGuid_EnvActivity_Fkey");

            migrationBuilder.RenameIndex(
                name: "IX_EnvironmentalTemplateActivities_Guid",
                table: "EnvTemplateActivity",
                newName: "IX_EnvTemplateActivity_Guid");

            migrationBuilder.RenameIndex(
                name: "IX_EnvironmentalParameters_PositionGuid_LegacyId",
                table: "ParameterFeatureEffects",
                newName: "IX_ParameterFeatureEffects_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_EnvironmentalParameters_Guid",
                table: "ParameterFeatureEffects",
                newName: "IX_ParameterFeatureEffects_Guid");

            migrationBuilder.RenameColumn(
                name: "EnvironmentalParameterId",
                table: "QFeatureEffects",
                newName: "ParameterFeatureEffectsId");

            migrationBuilder.RenameColumn(
                name: "EnvironmentalParameterGuid",
                table: "QFeatureEffects",
                newName: "ParameterFeatureEffectsGuid");

            migrationBuilder.RenameColumn(
                name: "EnvironmentalAssessmentDetailId",
                table: "QFeatureEffects",
                newName: "EnvFeatureAndEffectsDtlId");

            migrationBuilder.RenameIndex(
                name: "IX_EnvironmentalMeasurements_PositionGuid_LegacyId",
                table: "QFeatureEffects",
                newName: "IX_QFeatureEffects_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_EnvironmentalMeasurements_PositionGuid_EnvironmentalParameterId",
                table: "QFeatureEffects",
                newName: "IX_QFeatureEffects_PositionGuid_ParameterFeatureEffectsId");

            migrationBuilder.RenameIndex(
                name: "IX_EnvironmentalMeasurements_PositionGuid_EnvironmentalAssessmentDetailId",
                table: "QFeatureEffects",
                newName: "IX_QFeatureEffects_PositionGuid_EnvFeatureAndEffectsDtlId");

            migrationBuilder.RenameIndex(
                name: "IX_EnvironmentalMeasurements_Guid",
                table: "QFeatureEffects",
                newName: "IX_QFeatureEffects_Guid");

            migrationBuilder.RenameColumn(
                name: "ProcessType",
                table: "EnvEffects",
                newName: "EnvEffects_Ptype");

            migrationBuilder.RenameColumn(
                name: "Description",
                table: "EnvEffects",
                newName: "EnvEffects_Desc");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "EnvEffects",
                newName: "EnvEffects_Pkey");

            migrationBuilder.RenameIndex(
                name: "IX_EnvironmentalEffects_PositionGuid_LegacyId",
                table: "EnvEffects",
                newName: "IX_EnvEffects_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_EnvironmentalEffects_Guid",
                table: "EnvEffects",
                newName: "IX_EnvEffects_Guid");

            migrationBuilder.RenameColumn(
                name: "Type",
                table: "EnvEffectsList",
                newName: "EnvEffectsList_Type");

            migrationBuilder.RenameColumn(
                name: "TableValueId",
                table: "EnvEffectsList",
                newName: "TableValue_Fkey");

            migrationBuilder.RenameColumn(
                name: "EnvironmentalAssessmentDetailId",
                table: "EnvEffectsList",
                newName: "EnvFeatureAndEffectsDtl_Fkey");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "EnvEffectsList",
                newName: "EnvEffectsList_Pkey");

            migrationBuilder.RenameIndex(
                name: "IX_EnvironmentalEffectLinks_PositionGuid_LegacyId",
                table: "EnvEffectsList",
                newName: "IX_EnvEffectsList_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_EnvironmentalEffectLinks_PositionGuid_EnvironmentalAssessmentDetailId",
                table: "EnvEffectsList",
                newName: "IX_EnvEffectsList_PositionGuid_EnvFeatureAndEffectsDtl_Fkey");

            migrationBuilder.RenameIndex(
                name: "IX_EnvironmentalEffectLinks_Guid",
                table: "EnvEffectsList",
                newName: "IX_EnvEffectsList_Guid");

            migrationBuilder.RenameColumn(
                name: "Year",
                table: "EnvFeatureAndEffectsHdr",
                newName: "EnvFeatureAndEffectsHdr_Year");

            migrationBuilder.RenameColumn(
                name: "SendType",
                table: "EnvFeatureAndEffectsHdr",
                newName: "TypeSend");

            migrationBuilder.RenameColumn(
                name: "ProcessType",
                table: "EnvFeatureAndEffectsHdr",
                newName: "EnvFeatureAndEffectsHdr_Ptype");

            migrationBuilder.RenameColumn(
                name: "ProcessLevelId",
                table: "EnvFeatureAndEffectsHdr",
                newName: "ProcessLevel_Fkey");

            migrationBuilder.RenameColumn(
                name: "Date",
                table: "EnvFeatureAndEffectsHdr",
                newName: "EnvFeatureAndEffectsHdr_Date");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "EnvFeatureAndEffectsHdr",
                newName: "EnvFeatureAndEffectsHdr_Pkey");

            migrationBuilder.RenameIndex(
                name: "IX_EnvironmentalAssessments_PositionGuid_LegacyId",
                table: "EnvFeatureAndEffectsHdr",
                newName: "IX_EnvFeatureAndEffectsHdr_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_EnvironmentalAssessments_Guid",
                table: "EnvFeatureAndEffectsHdr",
                newName: "IX_EnvFeatureAndEffectsHdr_Guid");

            migrationBuilder.RenameColumn(
                name: "ToxicityScore",
                table: "EnvFeatureAndEffectsDtl",
                newName: "S_Sami");

            migrationBuilder.RenameColumn(
                name: "ToxicityId",
                table: "EnvFeatureAndEffectsDtl",
                newName: "TaxicId");

            migrationBuilder.RenameColumn(
                name: "SensitivityScore",
                table: "EnvFeatureAndEffectsDtl",
                newName: "S_Hasasiat");

            migrationBuilder.RenameColumn(
                name: "ResourceWasteScore",
                table: "EnvFeatureAndEffectsDtl",
                newName: "S_Tahlil");

            migrationBuilder.RenameColumn(
                name: "ResourceWasteId",
                table: "EnvFeatureAndEffectsDtl",
                newName: "WastOfReqId");

            migrationBuilder.RenameColumn(
                name: "Quantity",
                table: "EnvFeatureAndEffectsDtl",
                newName: "Q_Qty");

            migrationBuilder.RenameColumn(
                name: "ProbabilityScore",
                table: "EnvFeatureAndEffectsDtl",
                newName: "P_EhtemalVo");

            migrationBuilder.RenameColumn(
                name: "ProbabilityId",
                table: "EnvFeatureAndEffectsDtl",
                newName: "ProbabiliddadId");

            migrationBuilder.RenameColumn(
                name: "PhysicalScore",
                table: "EnvFeatureAndEffectsDtl",
                newName: "S_Fiziki");

            migrationBuilder.RenameColumn(
                name: "PhysicalId",
                table: "EnvFeatureAndEffectsDtl",
                newName: "PhsicalId");

            migrationBuilder.RenameColumn(
                name: "LifeCycleScore",
                table: "EnvFeatureAndEffectsDtl",
                newName: "S_Arzyabi");

            migrationBuilder.RenameColumn(
                name: "LegalRequirementScore",
                table: "EnvFeatureAndEffectsDtl",
                newName: "S_Elzamat");

            migrationBuilder.RenameColumn(
                name: "LegalRequirementId",
                table: "EnvFeatureAndEffectsDtl",
                newName: "LegalreqId");

            migrationBuilder.RenameColumn(
                name: "IsAbnormal",
                table: "EnvFeatureAndEffectsDtl",
                newName: "IsnotNormal");

            migrationBuilder.RenameColumn(
                name: "EnvironmentalAssessmentId",
                table: "EnvFeatureAndEffectsDtl",
                newName: "EnvFeatureAndEffectsHdr_Fkey");

            migrationBuilder.RenameColumn(
                name: "EnvironmentalActivityId",
                table: "EnvFeatureAndEffectsDtl",
                newName: "EnvActivity_Fkey");

            migrationBuilder.RenameColumn(
                name: "DischargeScore",
                table: "EnvFeatureAndEffectsDtl",
                newName: "S_Enteshar");

            migrationBuilder.RenameColumn(
                name: "DetectionScore",
                table: "EnvFeatureAndEffectsDtl",
                newName: "D_Ashkar");

            migrationBuilder.RenameColumn(
                name: "DegreeScore",
                table: "EnvFeatureAndEffectsDtl",
                newName: "S_Degree");

            migrationBuilder.RenameColumn(
                name: "ControlScore",
                table: "EnvFeatureAndEffectsDtl",
                newName: "S_Control");

            migrationBuilder.RenameColumn(
                name: "ControlCoefficient",
                table: "EnvFeatureAndEffectsDtl",
                newName: "CF_ZaribControl");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "EnvFeatureAndEffectsDtl",
                newName: "EnvFeatureAndEffectsDtl_Pkey");

            migrationBuilder.RenameIndex(
                name: "IX_EnvironmentalAssessmentDetails_PositionGuid_LegacyId",
                table: "EnvFeatureAndEffectsDtl",
                newName: "IX_EnvFeatureAndEffectsDtl_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_EnvironmentalAssessmentDetails_PositionGuid_EnvironmentalAssessmentId",
                table: "EnvFeatureAndEffectsDtl",
                newName: "IX_EnvFeatureAndEffectsDtl_PositionGuid_EnvFeatureAndEffectsHdr_Fkey");

            migrationBuilder.RenameIndex(
                name: "IX_EnvironmentalAssessmentDetails_PositionGuid_EnvironmentalActivityId",
                table: "EnvFeatureAndEffectsDtl",
                newName: "IX_EnvFeatureAndEffectsDtl_PositionGuid_EnvActivity_Fkey");

            migrationBuilder.RenameIndex(
                name: "IX_EnvironmentalAssessmentDetails_Guid",
                table: "EnvFeatureAndEffectsDtl",
                newName: "IX_EnvFeatureAndEffectsDtl_Guid");

            migrationBuilder.RenameColumn(
                name: "ProcessType",
                table: "EnvFeature",
                newName: "EnvFeature_PType");

            migrationBuilder.RenameColumn(
                name: "Description",
                table: "EnvFeature",
                newName: "EnvFeature_Desc");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "EnvFeature",
                newName: "EnvFeature_Pkey");

            migrationBuilder.RenameIndex(
                name: "IX_EnvironmentalAspects_PositionGuid_LegacyId",
                table: "EnvFeature",
                newName: "IX_EnvFeature_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_EnvironmentalAspects_Guid",
                table: "EnvFeature",
                newName: "IX_EnvFeature_Guid");

            migrationBuilder.RenameColumn(
                name: "Value",
                table: "EnvFeatureDefault",
                newName: "EnvFeatureDefault_Value");

            migrationBuilder.RenameColumn(
                name: "StartDate",
                table: "EnvFeatureDefault",
                newName: "EnvFeatureDefault_StartDate");

            migrationBuilder.RenameColumn(
                name: "Series",
                table: "EnvFeatureDefault",
                newName: "EnvFeatureDefault_Series");

            migrationBuilder.RenameColumn(
                name: "EndDate",
                table: "EnvFeatureDefault",
                newName: "EnvFeatureDefault_EndDate");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "EnvFeatureDefault",
                newName: "EnvFeatureDefault_Pkey");

            migrationBuilder.RenameIndex(
                name: "IX_EnvironmentalAspectDefaults_PositionGuid_LegacyId",
                table: "EnvFeatureDefault",
                newName: "IX_EnvFeatureDefault_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_EnvironmentalAspectDefaults_Guid",
                table: "EnvFeatureDefault",
                newName: "IX_EnvFeatureDefault_Guid");

            migrationBuilder.RenameColumn(
                name: "ProcessType",
                table: "EnvActivity",
                newName: "EnvActivity_Ptype");

            migrationBuilder.RenameColumn(
                name: "Exception",
                table: "EnvActivity",
                newName: "EnvActivity_Exception");

            migrationBuilder.RenameColumn(
                name: "Description",
                table: "EnvActivity",
                newName: "EnvActivity_Desc");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "EnvActivity",
                newName: "EnvActivity_Pkey");

            migrationBuilder.RenameIndex(
                name: "IX_EnvironmentalActivities_PositionGuid_LegacyId",
                table: "EnvActivity",
                newName: "IX_EnvActivity_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_EnvironmentalActivities_Guid",
                table: "EnvActivity",
                newName: "IX_EnvActivity_Guid");

            migrationBuilder.RenameColumn(
                name: "DurationNumber",
                table: "Durance",
                newName: "DuranceNo");

            migrationBuilder.RenameColumn(
                name: "DurationDescription",
                table: "Durance",
                newName: "DuranceDesc");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Durance",
                newName: "Durance_Pkey");

            migrationBuilder.RenameIndex(
                name: "IX_Durations_PositionGuid_LegacyId",
                table: "Durance",
                newName: "IX_Durance_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_Durations_Guid",
                table: "Durance",
                newName: "IX_Durance_Guid");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "DominoAffect",
                newName: "DominoAffectId");

            migrationBuilder.RenameIndex(
                name: "IX_DominoEffects_PositionGuid_LegacyId",
                table: "DominoAffect",
                newName: "IX_DominoAffect_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_DominoEffects_Guid",
                table: "DominoAffect",
                newName: "IX_DominoAffect_Guid");

            migrationBuilder.RenameColumn(
                name: "RiskHeaderId",
                table: "ControlHdr",
                newName: "RiskHdr_Fkey");

            migrationBuilder.RenameColumn(
                name: "RiskDetailId",
                table: "ControlHdr",
                newName: "RiskDtl_Fkey");

            migrationBuilder.RenameColumn(
                name: "ProjectId",
                table: "ControlHdr",
                newName: "Project_Fkey");

            migrationBuilder.RenameColumn(
                name: "ProcessStepId",
                table: "ControlHdr",
                newName: "FlwProcessBox_Fkey");

            migrationBuilder.RenameColumn(
                name: "ProcessPeriodId",
                table: "ControlHdr",
                newName: "ProcessDorehHdr_Fkey");

            migrationBuilder.RenameColumn(
                name: "Number",
                table: "ControlHdr",
                newName: "ControlHdr_Number");

            migrationBuilder.RenameColumn(
                name: "Date",
                table: "ControlHdr",
                newName: "ControlHdr_Date");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "ControlHdr",
                newName: "ControlHdr_Pkey");

            migrationBuilder.RenameIndex(
                name: "IX_ControlHeaders_PositionGuid_RiskHeaderId",
                table: "ControlHdr",
                newName: "IX_ControlHdr_PositionGuid_RiskHdr_Fkey");

            migrationBuilder.RenameIndex(
                name: "IX_ControlHeaders_PositionGuid_RiskDetailId",
                table: "ControlHdr",
                newName: "IX_ControlHdr_PositionGuid_RiskDtl_Fkey");

            migrationBuilder.RenameIndex(
                name: "IX_ControlHeaders_PositionGuid_ProcessStepId",
                table: "ControlHdr",
                newName: "IX_ControlHdr_PositionGuid_FlwProcessBox_Fkey");

            migrationBuilder.RenameIndex(
                name: "IX_ControlHeaders_PositionGuid_ProcessPeriodId",
                table: "ControlHdr",
                newName: "IX_ControlHdr_PositionGuid_ProcessDorehHdr_Fkey");

            migrationBuilder.RenameIndex(
                name: "IX_ControlHeaders_PositionGuid_LegacyId",
                table: "ControlHdr",
                newName: "IX_ControlHdr_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_ControlHeaders_Guid",
                table: "ControlHdr",
                newName: "IX_ControlHdr_Guid");

            migrationBuilder.RenameColumn(
                name: "StartDate",
                table: "ControlDtl",
                newName: "ControlDtl_StartDate");

            migrationBuilder.RenameColumn(
                name: "Resources",
                table: "ControlDtl",
                newName: "ControlDtl_Manabe");

            migrationBuilder.RenameColumn(
                name: "ProjectDetailId",
                table: "ControlDtl",
                newName: "ProjectDtl_Fkey");

            migrationBuilder.RenameColumn(
                name: "EndDate",
                table: "ControlDtl",
                newName: "ControlDtl_EndDate");

            migrationBuilder.RenameColumn(
                name: "Description",
                table: "ControlDtl",
                newName: "ControlDtl_Desc");

            migrationBuilder.RenameColumn(
                name: "ControlHeaderId",
                table: "ControlDtl",
                newName: "ControlHdr_Fkey");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "ControlDtl",
                newName: "ControlDtl_Pkey");

            migrationBuilder.RenameIndex(
                name: "IX_ControlDetails_PositionGuid_LegacyId",
                table: "ControlDtl",
                newName: "IX_ControlDtl_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_ControlDetails_PositionGuid_ControlHeaderId",
                table: "ControlDtl",
                newName: "IX_ControlDtl_PositionGuid_ControlHdr_Fkey");

            migrationBuilder.RenameIndex(
                name: "IX_ControlDetails_Guid",
                table: "ControlDtl",
                newName: "IX_ControlDtl_Guid");

            migrationBuilder.RenameIndex(
                name: "IX_Consequences_PositionGuid_Title",
                table: "Consequence",
                newName: "IX_Consequence_PositionGuid_Title");

            migrationBuilder.RenameIndex(
                name: "IX_Consequences_PositionGuid_LegacyId",
                table: "Consequence",
                newName: "IX_Consequence_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_Consequences_Guid",
                table: "Consequence",
                newName: "IX_Consequence_Guid");

            migrationBuilder.RenameColumn(
                name: "ComplexityNumber",
                table: "Complexity",
                newName: "ComplexityNo");

            migrationBuilder.RenameColumn(
                name: "ComplexityDescription",
                table: "Complexity",
                newName: "ComplexityDesc");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Complexity",
                newName: "Complexity_Pkey");

            migrationBuilder.RenameIndex(
                name: "IX_Complexities_PositionGuid_LegacyId",
                table: "Complexity",
                newName: "IX_Complexity_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_Complexities_Guid",
                table: "Complexity",
                newName: "IX_Complexity_Guid");

            migrationBuilder.RenameColumn(
                name: "VentureColumnId",
                table: "Compatibility",
                newName: "VentureColumnNameId");

            migrationBuilder.RenameColumn(
                name: "CompatibilityNumber",
                table: "Compatibility",
                newName: "CompatibilityNo");

            migrationBuilder.RenameColumn(
                name: "CompatibilityDescription",
                table: "Compatibility",
                newName: "CompatibilityDesc");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Compatibility",
                newName: "Compatibility_Pkey");

            migrationBuilder.RenameIndex(
                name: "IX_Compatibilities_PositionGuid_VentureColumnId",
                table: "Compatibility",
                newName: "IX_Compatibility_PositionGuid_VentureColumnNameId");

            migrationBuilder.RenameIndex(
                name: "IX_Compatibilities_PositionGuid_LegacyId",
                table: "Compatibility",
                newName: "IX_Compatibility_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_Compatibilities_Guid",
                table: "Compatibility",
                newName: "IX_Compatibility_Guid");

            migrationBuilder.RenameColumn(
                name: "ProcessType",
                table: "Approach",
                newName: "Approach_pType");

            migrationBuilder.RenameColumn(
                name: "Description",
                table: "Approach",
                newName: "Approach_Desc");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Approach",
                newName: "Approach_Pkey");

            migrationBuilder.RenameIndex(
                name: "IX_Approaches_PositionGuid_LegacyId",
                table: "Approach",
                newName: "IX_Approach_PositionGuid_LegacyId");

            migrationBuilder.RenameIndex(
                name: "IX_Approaches_Guid",
                table: "Approach",
                newName: "IX_Approach_Guid");

            migrationBuilder.AddPrimaryKey(
                name: "PK_WorkFlow",
                table: "WorkFlow",
                column: "WorkFlow_Pkey");

            migrationBuilder.AddPrimaryKey(
                name: "PK_VentureStrategyImpact",
                table: "VentureStrategyImpact",
                column: "Id");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_Venture_PositionGuid_Venture_Pkey",
                table: "Venture",
                columns: new[] { "PositionGuid", "Venture_Pkey" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_Venture",
                table: "Venture",
                column: "Venture_Pkey");

            migrationBuilder.AddPrimaryKey(
                name: "PK_RelationOfficeVenture",
                table: "RelationOfficeVenture",
                column: "RelationOfficeVenture_Pkey");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_RelationPersVenture_PositionGuid_RelationPersVenture_Pkey",
                table: "RelationPersVenture",
                columns: new[] { "PositionGuid", "RelationPersVenture_Pkey" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_RelationPersVenture",
                table: "RelationPersVenture",
                column: "RelationPersVenture_Pkey");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_VentureResponse_PositionGuid_VentureResponse_Pkey",
                table: "VentureResponse",
                columns: new[] { "PositionGuid", "VentureResponse_Pkey" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_VentureResponse",
                table: "VentureResponse",
                column: "VentureResponse_Pkey");

            migrationBuilder.AddPrimaryKey(
                name: "PK_VentureRelation",
                table: "VentureRelation",
                column: "VentureRelation_Pkey");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_Tbl_Probability_PositionGuid_Probability_Pkey",
                table: "Tbl_Probability",
                columns: new[] { "PositionGuid", "Probability_Pkey" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_Tbl_Probability",
                table: "Tbl_Probability",
                column: "Probability_Pkey");

            migrationBuilder.AddPrimaryKey(
                name: "PK_VenturePositive",
                table: "VenturePositive",
                column: "VenturePositive_Pkey");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_VenturePeriod_PositionGuid_VenturePeriod_Pkey",
                table: "VenturePeriod",
                columns: new[] { "PositionGuid", "VenturePeriod_Pkey" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_VenturePeriod",
                table: "VenturePeriod",
                column: "VenturePeriod_Pkey");

            migrationBuilder.AddPrimaryKey(
                name: "PK_VentureMerge",
                table: "VentureMerge",
                column: "ID");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_VentureControliType_PositionGuid_VentureControliType_Pkey",
                table: "VentureControliType",
                columns: new[] { "PositionGuid", "VentureControliType_Pkey" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_VentureControliType",
                table: "VentureControliType",
                column: "VentureControliType_Pkey");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_VentureControliState_PositionGuid_VentureControliState_Pkey",
                table: "VentureControliState",
                columns: new[] { "PositionGuid", "VentureControliState_Pkey" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_VentureControliState",
                table: "VentureControliState",
                column: "VentureControliState_Pkey");

            migrationBuilder.AddPrimaryKey(
                name: "PK_VentureControli",
                table: "VentureControli",
                column: "VentureControli_Pkey");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_VentureColumnName_PositionGuid_Id",
                table: "VentureColumnName",
                columns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_VentureColumnName",
                table: "VentureColumnName",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_VentureAnalize",
                table: "VentureAnalize",
                column: "VentureAnalize_Pkey");

            migrationBuilder.AddPrimaryKey(
                name: "PK_VentureAgent",
                table: "VentureAgent",
                column: "VentureAgent_Pkey");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_Imediacy_PositionGuid_Imediacy_Pkey",
                table: "Imediacy",
                columns: new[] { "PositionGuid", "Imediacy_Pkey" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_Imediacy",
                table: "Imediacy",
                column: "Imediacy_Pkey");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_StraImpactItem_PositionGuid_Id",
                table: "StraImpactItem",
                columns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_StraImpactItem",
                table: "StraImpactItem",
                column: "Id");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_RiskType_PositionGuid_Id",
                table: "RiskType",
                columns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_RiskType",
                table: "RiskType",
                column: "Id");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_Strategies_PositionGuid_Id",
                table: "Strategies",
                columns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_Strategies",
                table: "Strategies",
                column: "Id");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_ForceRisk_PositionGuid_ForceRisk_Pkey",
                table: "ForceRisk",
                columns: new[] { "PositionGuid", "ForceRisk_Pkey" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_ForceRisk",
                table: "ForceRisk",
                column: "ForceRisk_Pkey");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_RiskMain_PositionGuid_RiskMain_Pkey",
                table: "RiskMain",
                columns: new[] { "PositionGuid", "RiskMain_Pkey" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_RiskMain",
                table: "RiskMain",
                column: "RiskMain_Pkey");

            migrationBuilder.AddPrimaryKey(
                name: "PK_RiskActions",
                table: "RiskActions",
                column: "RiskActions_Pkey");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_IdentityHdr_PositionGuid_IdentityHdr_Pkey",
                table: "IdentityHdr",
                columns: new[] { "PositionGuid", "IdentityHdr_Pkey" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_IdentityHdr",
                table: "IdentityHdr",
                column: "IdentityHdr_Pkey");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_RiskHdr_PositionGuid_RiskHdr_Pkey",
                table: "RiskHdr",
                columns: new[] { "PositionGuid", "RiskHdr_Pkey" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_RiskHdr",
                table: "RiskHdr",
                column: "RiskHdr_Pkey");

            migrationBuilder.AddPrimaryKey(
                name: "PK_GradeRisk",
                table: "GradeRisk",
                column: "GradeRisk_Pkey");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AccessRiskForms",
                table: "AccessRiskForms",
                column: "AccessRiskForms_Pkey");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_RiskDtl_PositionGuid_RiskDtl_Pkey",
                table: "RiskDtl",
                columns: new[] { "PositionGuid", "RiskDtl_Pkey" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_RiskDtl",
                table: "RiskDtl",
                column: "RiskDtl_Pkey");

            migrationBuilder.AddPrimaryKey(
                name: "PK_TblConvertRisk",
                table: "TblConvertRisk",
                column: "TblConvertRisk_Pkey");

            migrationBuilder.AddPrimaryKey(
                name: "PK_RiskControl",
                table: "RiskControl",
                column: "RiskControl_Pkey");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_RiskForms_PositionGuid_RiskForms_Pkey",
                table: "RiskForms",
                columns: new[] { "PositionGuid", "RiskForms_Pkey" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_RiskForms",
                table: "RiskForms",
                column: "RiskForms_Pkey");

            migrationBuilder.AddPrimaryKey(
                name: "PK_RiskAnalizeLog",
                table: "RiskAnalizeLog",
                column: "RiskAnalizeLog_Pkey");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_RiskAnalize_PositionGuid_RiskAnalize_Pkey",
                table: "RiskAnalize",
                columns: new[] { "PositionGuid", "RiskAnalize_Pkey" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_RiskAnalize",
                table: "RiskAnalize",
                column: "RiskAnalize_Pkey");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_FlwProcessBox_PositionGuid_FlwProcessBox_Pkey",
                table: "FlwProcessBox",
                columns: new[] { "PositionGuid", "FlwProcessBox_Pkey" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_FlwProcessBox",
                table: "FlwProcessBox",
                column: "FlwProcessBox_Pkey");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_ProcessDorehHdr_PositionGuid_ProcessDorehHdr_Pkey",
                table: "ProcessDorehHdr",
                columns: new[] { "PositionGuid", "ProcessDorehHdr_Pkey" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_ProcessDorehHdr",
                table: "ProcessDorehHdr",
                column: "ProcessDorehHdr_Pkey");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_Probability_PositionGuid_Id",
                table: "Probability",
                columns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_Probability",
                table: "Probability",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_OperationLog",
                table: "OperationLog",
                column: "Guid");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_JobHazardsHdr_PositionGuid_Id",
                table: "JobHazardsHdr",
                columns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_JobHazardsHdr",
                table: "JobHazardsHdr",
                column: "Id");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_JobHazardsPeriod_PositionGuid_Id",
                table: "JobHazardsPeriod",
                columns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_JobHazardsPeriod",
                table: "JobHazardsPeriod",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_JobHazardsAgent",
                table: "JobHazardsAgent",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_JobHazardsAnalize",
                table: "JobHazardsAnalize",
                column: "Id");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_RiskTypeInside_PositionGuid_RiskTypeInside_Pkey",
                table: "RiskTypeInside",
                columns: new[] { "PositionGuid", "RiskTypeInside_Pkey" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_RiskTypeInside",
                table: "RiskTypeInside",
                column: "RiskTypeInside_Pkey");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_Intensity_PositionGuid_Intensity_Pkey",
                table: "Intensity",
                columns: new[] { "PositionGuid", "Intensity_Pkey" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_Intensity",
                table: "Intensity",
                column: "Intensity_Pkey");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_HdrStructure_PositionGuid_HdrStructure_Pkey",
                table: "HdrStructure",
                columns: new[] { "PositionGuid", "HdrStructure_Pkey" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_HdrStructure",
                table: "HdrStructure",
                column: "HdrStructure_Pkey");

            migrationBuilder.AddPrimaryKey(
                name: "PK_DtlStructure",
                table: "DtlStructure",
                column: "DtlStructure_Pkey");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_AffectDomain_PositionGuid_AffectDomainId",
                table: "AffectDomain",
                columns: new[] { "PositionGuid", "AffectDomainId" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_AffectDomain",
                table: "AffectDomain",
                column: "AffectDomainId");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_Impact_PositionGuid_Impact_Pkey",
                table: "Impact",
                columns: new[] { "PositionGuid", "Impact_Pkey" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_Impact",
                table: "Impact",
                column: "Impact_Pkey");

            migrationBuilder.AddPrimaryKey(
                name: "PK_IdentityComManage",
                table: "IdentityComManage",
                column: "IdentityComManage_Pkey");

            migrationBuilder.AddPrimaryKey(
                name: "PK_IdentityComControl",
                table: "IdentityComControl",
                column: "IdentityComControl_Pkey");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_HazarsType_PositionGuid_Id",
                table: "HazarsType",
                columns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_HazarsType",
                table: "HazarsType",
                column: "Id");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_TblForms_PositionGuid_TblForms_Pkey",
                table: "TblForms",
                columns: new[] { "PositionGuid", "TblForms_Pkey" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_TblForms",
                table: "TblForms",
                column: "TblForms_Pkey");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_EnvTemplateOffice_PositionGuid_EnvTemplateOffice_Pkey",
                table: "EnvTemplateOffice",
                columns: new[] { "PositionGuid", "EnvTemplateOffice_Pkey" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_EnvTemplateOffice",
                table: "EnvTemplateOffice",
                column: "EnvTemplateOffice_Pkey");

            migrationBuilder.AddPrimaryKey(
                name: "PK_EnvTemplateFeature",
                table: "EnvTemplateFeature",
                column: "EnvTemplateFeature_Pkey");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_EnvTemplateActivity_PositionGuid_EnvTemplateActivity_Pkey",
                table: "EnvTemplateActivity",
                columns: new[] { "PositionGuid", "EnvTemplateActivity_Pkey" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_EnvTemplateActivity",
                table: "EnvTemplateActivity",
                column: "EnvTemplateActivity_Pkey");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_ParameterFeatureEffects_PositionGuid_Id",
                table: "ParameterFeatureEffects",
                columns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_ParameterFeatureEffects",
                table: "ParameterFeatureEffects",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_QFeatureEffects",
                table: "QFeatureEffects",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_EnvEffects",
                table: "EnvEffects",
                column: "EnvEffects_Pkey");

            migrationBuilder.AddPrimaryKey(
                name: "PK_EnvEffectsList",
                table: "EnvEffectsList",
                column: "EnvEffectsList_Pkey");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_EnvFeatureAndEffectsHdr_PositionGuid_EnvFeatureAndEffectsHdr_Pkey",
                table: "EnvFeatureAndEffectsHdr",
                columns: new[] { "PositionGuid", "EnvFeatureAndEffectsHdr_Pkey" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_EnvFeatureAndEffectsHdr",
                table: "EnvFeatureAndEffectsHdr",
                column: "EnvFeatureAndEffectsHdr_Pkey");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_EnvFeatureAndEffectsDtl_PositionGuid_EnvFeatureAndEffectsDtl_Pkey",
                table: "EnvFeatureAndEffectsDtl",
                columns: new[] { "PositionGuid", "EnvFeatureAndEffectsDtl_Pkey" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_EnvFeatureAndEffectsDtl",
                table: "EnvFeatureAndEffectsDtl",
                column: "EnvFeatureAndEffectsDtl_Pkey");

            migrationBuilder.AddPrimaryKey(
                name: "PK_EnvFeature",
                table: "EnvFeature",
                column: "EnvFeature_Pkey");

            migrationBuilder.AddPrimaryKey(
                name: "PK_EnvFeatureDefault",
                table: "EnvFeatureDefault",
                column: "EnvFeatureDefault_Pkey");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_EnvActivity_PositionGuid_EnvActivity_Pkey",
                table: "EnvActivity",
                columns: new[] { "PositionGuid", "EnvActivity_Pkey" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_EnvActivity",
                table: "EnvActivity",
                column: "EnvActivity_Pkey");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_Durance_PositionGuid_Durance_Pkey",
                table: "Durance",
                columns: new[] { "PositionGuid", "Durance_Pkey" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_Durance",
                table: "Durance",
                column: "Durance_Pkey");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_DominoAffect_PositionGuid_DominoAffectId",
                table: "DominoAffect",
                columns: new[] { "PositionGuid", "DominoAffectId" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_DominoAffect",
                table: "DominoAffect",
                column: "DominoAffectId");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_ControlHdr_PositionGuid_ControlHdr_Pkey",
                table: "ControlHdr",
                columns: new[] { "PositionGuid", "ControlHdr_Pkey" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_ControlHdr",
                table: "ControlHdr",
                column: "ControlHdr_Pkey");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ControlDtl",
                table: "ControlDtl",
                column: "ControlDtl_Pkey");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_Consequence_PositionGuid_Id",
                table: "Consequence",
                columns: new[] { "PositionGuid", "Id" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_Consequence",
                table: "Consequence",
                column: "Id");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_Complexity_PositionGuid_Complexity_Pkey",
                table: "Complexity",
                columns: new[] { "PositionGuid", "Complexity_Pkey" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_Complexity",
                table: "Complexity",
                column: "Complexity_Pkey");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_Compatibility_PositionGuid_Compatibility_Pkey",
                table: "Compatibility",
                columns: new[] { "PositionGuid", "Compatibility_Pkey" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_Compatibility",
                table: "Compatibility",
                column: "Compatibility_Pkey");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_Approach_PositionGuid_Approach_Pkey",
                table: "Approach",
                columns: new[] { "PositionGuid", "Approach_Pkey" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_Approach",
                table: "Approach",
                column: "Approach_Pkey");

            migrationBuilder.CreateIndex(
                name: "IX_GradeRisk_PositionGuid_Probability_Fkey_Consequence_Fkey",
                table: "GradeRisk",
                columns: new[] { "PositionGuid", "Probability_Fkey", "Consequence_Fkey" },
                unique: true,
                filter: "[Probability_Fkey] IS NOT NULL AND [Consequence_Fkey] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AccessRiskForms_PositionGuid_RiskForms_Fkey",
                table: "AccessRiskForms",
                columns: new[] { "PositionGuid", "RiskForms_Fkey" },
                unique: true,
                filter: "[RiskForms_Fkey] IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_AccessRiskForms_RiskForms_PositionGuid_RiskForms_Fkey",
                table: "AccessRiskForms",
                columns: new[] { "PositionGuid", "RiskForms_Fkey" },
                principalTable: "RiskForms",
                principalColumns: new[] { "PositionGuid", "RiskForms_Pkey" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Compatibility_VentureColumnName_PositionGuid_VentureColumnNameId",
                table: "Compatibility",
                columns: new[] { "PositionGuid", "VentureColumnNameId" },
                principalTable: "VentureColumnName",
                principalColumns: new[] { "PositionGuid", "Id" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ControlDtl_ControlHdr_PositionGuid_ControlHdr_Fkey",
                table: "ControlDtl",
                columns: new[] { "PositionGuid", "ControlHdr_Fkey" },
                principalTable: "ControlHdr",
                principalColumns: new[] { "PositionGuid", "ControlHdr_Pkey" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ControlHdr_FlwProcessBox_PositionGuid_FlwProcessBox_Fkey",
                table: "ControlHdr",
                columns: new[] { "PositionGuid", "FlwProcessBox_Fkey" },
                principalTable: "FlwProcessBox",
                principalColumns: new[] { "PositionGuid", "FlwProcessBox_Pkey" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ControlHdr_ProcessDorehHdr_PositionGuid_ProcessDorehHdr_Fkey",
                table: "ControlHdr",
                columns: new[] { "PositionGuid", "ProcessDorehHdr_Fkey" },
                principalTable: "ProcessDorehHdr",
                principalColumns: new[] { "PositionGuid", "ProcessDorehHdr_Pkey" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ControlHdr_RiskDtl_PositionGuid_RiskDtl_Fkey",
                table: "ControlHdr",
                columns: new[] { "PositionGuid", "RiskDtl_Fkey" },
                principalTable: "RiskDtl",
                principalColumns: new[] { "PositionGuid", "RiskDtl_Pkey" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ControlHdr_RiskHdr_PositionGuid_RiskHdr_Fkey",
                table: "ControlHdr",
                columns: new[] { "PositionGuid", "RiskHdr_Fkey" },
                principalTable: "RiskHdr",
                principalColumns: new[] { "PositionGuid", "RiskHdr_Pkey" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_DtlStructure_HdrStructure_PositionGuid_HdrStructure_Fkey",
                table: "DtlStructure",
                columns: new[] { "PositionGuid", "HdrStructure_Fkey" },
                principalTable: "HdrStructure",
                principalColumns: new[] { "PositionGuid", "HdrStructure_Pkey" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_EnvEffectsList_EnvFeatureAndEffectsDtl_PositionGuid_EnvFeatureAndEffectsDtl_Fkey",
                table: "EnvEffectsList",
                columns: new[] { "PositionGuid", "EnvFeatureAndEffectsDtl_Fkey" },
                principalTable: "EnvFeatureAndEffectsDtl",
                principalColumns: new[] { "PositionGuid", "EnvFeatureAndEffectsDtl_Pkey" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_EnvFeatureAndEffectsDtl_EnvActivity_PositionGuid_EnvActivity_Fkey",
                table: "EnvFeatureAndEffectsDtl",
                columns: new[] { "PositionGuid", "EnvActivity_Fkey" },
                principalTable: "EnvActivity",
                principalColumns: new[] { "PositionGuid", "EnvActivity_Pkey" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_EnvFeatureAndEffectsDtl_EnvFeatureAndEffectsHdr_PositionGuid_EnvFeatureAndEffectsHdr_Fkey",
                table: "EnvFeatureAndEffectsDtl",
                columns: new[] { "PositionGuid", "EnvFeatureAndEffectsHdr_Fkey" },
                principalTable: "EnvFeatureAndEffectsHdr",
                principalColumns: new[] { "PositionGuid", "EnvFeatureAndEffectsHdr_Pkey" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_EnvTemplateActivity_EnvActivity_PositionGuid_EnvActivity_Fkey",
                table: "EnvTemplateActivity",
                columns: new[] { "PositionGuid", "EnvActivity_Fkey" },
                principalTable: "EnvActivity",
                principalColumns: new[] { "PositionGuid", "EnvActivity_Pkey" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_EnvTemplateActivity_EnvTemplateOffice_PositionGuid_EnvTemplateOffice_Fkey",
                table: "EnvTemplateActivity",
                columns: new[] { "PositionGuid", "EnvTemplateOffice_Fkey" },
                principalTable: "EnvTemplateOffice",
                principalColumns: new[] { "PositionGuid", "EnvTemplateOffice_Pkey" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_EnvTemplateFeature_EnvTemplateActivity_PositionGuid_EnvTemplateActivity_Fkey",
                table: "EnvTemplateFeature",
                columns: new[] { "PositionGuid", "EnvTemplateActivity_Fkey" },
                principalTable: "EnvTemplateActivity",
                principalColumns: new[] { "PositionGuid", "EnvTemplateActivity_Pkey" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ForceRisk_Approach_PositionGuid_Approach_Fkey",
                table: "ForceRisk",
                columns: new[] { "PositionGuid", "Approach_Fkey" },
                principalTable: "Approach",
                principalColumns: new[] { "PositionGuid", "Approach_Pkey" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_GradeRisk_Consequence_PositionGuid_Consequence_Fkey",
                table: "GradeRisk",
                columns: new[] { "PositionGuid", "Consequence_Fkey" },
                principalTable: "Consequence",
                principalColumns: new[] { "PositionGuid", "Id" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_GradeRisk_ForceRisk_PositionGuid_ForceRisk_Fkey",
                table: "GradeRisk",
                columns: new[] { "PositionGuid", "ForceRisk_Fkey" },
                principalTable: "ForceRisk",
                principalColumns: new[] { "PositionGuid", "ForceRisk_Pkey" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_GradeRisk_Probability_PositionGuid_Probability_Fkey",
                table: "GradeRisk",
                columns: new[] { "PositionGuid", "Probability_Fkey" },
                principalTable: "Probability",
                principalColumns: new[] { "PositionGuid", "Id" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_IdentityComControl_IdentityHdr_PositionGuid_IdentityHdr_Fkey",
                table: "IdentityComControl",
                columns: new[] { "PositionGuid", "IdentityHdr_Fkey" },
                principalTable: "IdentityHdr",
                principalColumns: new[] { "PositionGuid", "IdentityHdr_Pkey" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_IdentityComManage_IdentityHdr_PositionGuid_IdentityHdr_Fkey",
                table: "IdentityComManage",
                columns: new[] { "PositionGuid", "IdentityHdr_Fkey" },
                principalTable: "IdentityHdr",
                principalColumns: new[] { "PositionGuid", "IdentityHdr_Pkey" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_IdentityHdr_RiskDtl_PositionGuid_RiskDtl_Fkey",
                table: "IdentityHdr",
                columns: new[] { "PositionGuid", "RiskDtl_Fkey" },
                principalTable: "RiskDtl",
                principalColumns: new[] { "PositionGuid", "RiskDtl_Pkey" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_IdentityHdr_RiskHdr_PositionGuid_RiskHdr_Fkey",
                table: "IdentityHdr",
                columns: new[] { "PositionGuid", "RiskHdr_Fkey" },
                principalTable: "RiskHdr",
                principalColumns: new[] { "PositionGuid", "RiskHdr_Pkey" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_IdentityHdr_RiskTypeInside_PositionGuid_RiskTypeInside_Fkey",
                table: "IdentityHdr",
                columns: new[] { "PositionGuid", "RiskTypeInside_Fkey" },
                principalTable: "RiskTypeInside",
                principalColumns: new[] { "PositionGuid", "RiskTypeInside_Pkey" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Intensity_VentureColumnName_PositionGuid_VentureColumnNameId",
                table: "Intensity",
                columns: new[] { "PositionGuid", "VentureColumnNameId" },
                principalTable: "VentureColumnName",
                principalColumns: new[] { "PositionGuid", "Id" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_JobHazardsAgent_JobHazardsHdr_PositionGuid_JobHazardsHdrId",
                table: "JobHazardsAgent",
                columns: new[] { "PositionGuid", "JobHazardsHdrId" },
                principalTable: "JobHazardsHdr",
                principalColumns: new[] { "PositionGuid", "Id" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_JobHazardsAnalize_Intensity_PositionGuid_IntensityId",
                table: "JobHazardsAnalize",
                columns: new[] { "PositionGuid", "IntensityId" },
                principalTable: "Intensity",
                principalColumns: new[] { "PositionGuid", "Intensity_Pkey" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_JobHazardsAnalize_JobHazardsHdr_PositionGuid_JobHazardsHdrId",
                table: "JobHazardsAnalize",
                columns: new[] { "PositionGuid", "JobHazardsHdrId" },
                principalTable: "JobHazardsHdr",
                principalColumns: new[] { "PositionGuid", "Id" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_JobHazardsAnalize_JobHazardsPeriod_PositionGuid_JobHazardsPeriodId",
                table: "JobHazardsAnalize",
                columns: new[] { "PositionGuid", "JobHazardsPeriodId" },
                principalTable: "JobHazardsPeriod",
                principalColumns: new[] { "PositionGuid", "Id" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_JobHazardsAnalize_Tbl_Probability_PositionGuid_TblProbabilityId",
                table: "JobHazardsAnalize",
                columns: new[] { "PositionGuid", "TblProbabilityId" },
                principalTable: "Tbl_Probability",
                principalColumns: new[] { "PositionGuid", "Probability_Pkey" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_JobHazardsHdr_FlwProcessBox_PositionGuid_FlwProcBoxId",
                table: "JobHazardsHdr",
                columns: new[] { "PositionGuid", "FlwProcBoxId" },
                principalTable: "FlwProcessBox",
                principalColumns: new[] { "PositionGuid", "FlwProcessBox_Pkey" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_JobHazardsHdr_HazarsType_PositionGuid_HazarsTypeId",
                table: "JobHazardsHdr",
                columns: new[] { "PositionGuid", "HazarsTypeId" },
                principalTable: "HazarsType",
                principalColumns: new[] { "PositionGuid", "Id" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_JobHazardsHdr_JobHazardsPeriod_PositionGuid_JobHazardsPeriodId",
                table: "JobHazardsHdr",
                columns: new[] { "PositionGuid", "JobHazardsPeriodId" },
                principalTable: "JobHazardsPeriod",
                principalColumns: new[] { "PositionGuid", "Id" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_JobHazardsHdr_ProcessDorehHdr_PositionGuid_ProcessDorehHdrId",
                table: "JobHazardsHdr",
                columns: new[] { "PositionGuid", "ProcessDorehHdrId" },
                principalTable: "ProcessDorehHdr",
                principalColumns: new[] { "PositionGuid", "ProcessDorehHdr_Pkey" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ProcessDorehHdr_TblForms_PositionGuid_TblForms_Fkey",
                table: "ProcessDorehHdr",
                columns: new[] { "PositionGuid", "TblForms_Fkey" },
                principalTable: "TblForms",
                principalColumns: new[] { "PositionGuid", "TblForms_Pkey" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_QFeatureEffects_EnvFeatureAndEffectsDtl_PositionGuid_EnvFeatureAndEffectsDtlId",
                table: "QFeatureEffects",
                columns: new[] { "PositionGuid", "EnvFeatureAndEffectsDtlId" },
                principalTable: "EnvFeatureAndEffectsDtl",
                principalColumns: new[] { "PositionGuid", "EnvFeatureAndEffectsDtl_Pkey" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_QFeatureEffects_ParameterFeatureEffects_PositionGuid_ParameterFeatureEffectsId",
                table: "QFeatureEffects",
                columns: new[] { "PositionGuid", "ParameterFeatureEffectsId" },
                principalTable: "ParameterFeatureEffects",
                principalColumns: new[] { "PositionGuid", "Id" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RelationOfficeVenture_RelationPersVenture_PositionGuid_RelationPersVenture_Fkey",
                table: "RelationOfficeVenture",
                columns: new[] { "PositionGuid", "RelationPersVenture_Fkey" },
                principalTable: "RelationPersVenture",
                principalColumns: new[] { "PositionGuid", "RelationPersVenture_Pkey" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RiskActions_RiskDtl_PositionGuid_RiskDtl_Fkey",
                table: "RiskActions",
                columns: new[] { "PositionGuid", "RiskDtl_Fkey" },
                principalTable: "RiskDtl",
                principalColumns: new[] { "PositionGuid", "RiskDtl_Pkey" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RiskAnalize_Consequence_PositionGuid_Consequence_Fkey",
                table: "RiskAnalize",
                columns: new[] { "PositionGuid", "Consequence_Fkey" },
                principalTable: "Consequence",
                principalColumns: new[] { "PositionGuid", "Id" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RiskAnalize_FlwProcessBox_PositionGuid_FlwProcessBox_Fkey",
                table: "RiskAnalize",
                columns: new[] { "PositionGuid", "FlwProcessBox_Fkey" },
                principalTable: "FlwProcessBox",
                principalColumns: new[] { "PositionGuid", "FlwProcessBox_Pkey" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RiskAnalize_Probability_PositionGuid_Probability_Fkey",
                table: "RiskAnalize",
                columns: new[] { "PositionGuid", "Probability_Fkey" },
                principalTable: "Probability",
                principalColumns: new[] { "PositionGuid", "Id" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RiskAnalize_ProcessDorehHdr_PositionGuid_ProcessDorehHdr_Fkey",
                table: "RiskAnalize",
                columns: new[] { "PositionGuid", "ProcessDorehHdr_Fkey" },
                principalTable: "ProcessDorehHdr",
                principalColumns: new[] { "PositionGuid", "ProcessDorehHdr_Pkey" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RiskAnalize_RiskMain_PositionGuid_RiskMain_Fkey",
                table: "RiskAnalize",
                columns: new[] { "PositionGuid", "RiskMain_Fkey" },
                principalTable: "RiskMain",
                principalColumns: new[] { "PositionGuid", "RiskMain_Pkey" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RiskAnalizeLog_Consequence_PositionGuid_Consequence_AfterFkey",
                table: "RiskAnalizeLog",
                columns: new[] { "PositionGuid", "Consequence_AfterFkey" },
                principalTable: "Consequence",
                principalColumns: new[] { "PositionGuid", "Id" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RiskAnalizeLog_Consequence_PositionGuid_Consequence_BeforeFkey",
                table: "RiskAnalizeLog",
                columns: new[] { "PositionGuid", "Consequence_BeforeFkey" },
                principalTable: "Consequence",
                principalColumns: new[] { "PositionGuid", "Id" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RiskAnalizeLog_FlwProcessBox_PositionGuid_FlwProcessBox_Fkey",
                table: "RiskAnalizeLog",
                columns: new[] { "PositionGuid", "FlwProcessBox_Fkey" },
                principalTable: "FlwProcessBox",
                principalColumns: new[] { "PositionGuid", "FlwProcessBox_Pkey" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RiskAnalizeLog_Probability_PositionGuid_Probability_BeforeFkey",
                table: "RiskAnalizeLog",
                columns: new[] { "PositionGuid", "Probability_BeforeFkey" },
                principalTable: "Probability",
                principalColumns: new[] { "PositionGuid", "Id" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RiskAnalizeLog_ProcessDorehHdr_PositionGuid_ProcessDorehHdr_Fkey",
                table: "RiskAnalizeLog",
                columns: new[] { "PositionGuid", "ProcessDorehHdr_Fkey" },
                principalTable: "ProcessDorehHdr",
                principalColumns: new[] { "PositionGuid", "ProcessDorehHdr_Pkey" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RiskAnalizeLog_RiskAnalize_PositionGuid_RiskAnalize_Fkey",
                table: "RiskAnalizeLog",
                columns: new[] { "PositionGuid", "RiskAnalize_Fkey" },
                principalTable: "RiskAnalize",
                principalColumns: new[] { "PositionGuid", "RiskAnalize_Pkey" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RiskAnalizeLog_RiskMain_PositionGuid_RiskMain_Fkey",
                table: "RiskAnalizeLog",
                columns: new[] { "PositionGuid", "RiskMain_Fkey" },
                principalTable: "RiskMain",
                principalColumns: new[] { "PositionGuid", "RiskMain_Pkey" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RiskControl_RiskAnalize_PositionGuid_RiskAnalize_Fkey",
                table: "RiskControl",
                columns: new[] { "PositionGuid", "RiskAnalize_Fkey" },
                principalTable: "RiskAnalize",
                principalColumns: new[] { "PositionGuid", "RiskAnalize_Pkey" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RiskControl_RiskMain_PositionGuid_RiskMain_Fkey",
                table: "RiskControl",
                columns: new[] { "PositionGuid", "RiskMain_Fkey" },
                principalTable: "RiskMain",
                principalColumns: new[] { "PositionGuid", "RiskMain_Pkey" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RiskDtl_Consequence_PositionGuid_Consequence_Fkey",
                table: "RiskDtl",
                columns: new[] { "PositionGuid", "Consequence_Fkey" },
                principalTable: "Consequence",
                principalColumns: new[] { "PositionGuid", "Id" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RiskDtl_Probability_PositionGuid_Probability_Fkey",
                table: "RiskDtl",
                columns: new[] { "PositionGuid", "Probability_Fkey" },
                principalTable: "Probability",
                principalColumns: new[] { "PositionGuid", "Id" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RiskDtl_RiskHdr_PositionGuid_RiskHdr_Fkey",
                table: "RiskDtl",
                columns: new[] { "PositionGuid", "RiskHdr_Fkey" },
                principalTable: "RiskHdr",
                principalColumns: new[] { "PositionGuid", "RiskHdr_Pkey" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RiskDtl_RiskType_PositionGuid_RiskType_Fkey",
                table: "RiskDtl",
                columns: new[] { "PositionGuid", "RiskType_Fkey" },
                principalTable: "RiskType",
                principalColumns: new[] { "PositionGuid", "Id" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RiskHdr_FlwProcessBox_PositionGuid_FlwProcessBox_Fkey",
                table: "RiskHdr",
                columns: new[] { "PositionGuid", "FlwProcessBox_Fkey" },
                principalTable: "FlwProcessBox",
                principalColumns: new[] { "PositionGuid", "FlwProcessBox_Pkey" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RiskHdr_ProcessDorehHdr_PositionGuid_ProcessDorehHdr_Fkey",
                table: "RiskHdr",
                columns: new[] { "PositionGuid", "ProcessDorehHdr_Fkey" },
                principalTable: "ProcessDorehHdr",
                principalColumns: new[] { "PositionGuid", "ProcessDorehHdr_Pkey" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RiskHdr_RiskForms_PositionGuid_RiskForms_Fkey",
                table: "RiskHdr",
                columns: new[] { "PositionGuid", "RiskForms_Fkey" },
                principalTable: "RiskForms",
                principalColumns: new[] { "PositionGuid", "RiskForms_Pkey" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RiskMain_RiskForms_PositionGuid_RiskForms_Fkey",
                table: "RiskMain",
                columns: new[] { "PositionGuid", "RiskForms_Fkey" },
                principalTable: "RiskForms",
                principalColumns: new[] { "PositionGuid", "RiskForms_Pkey" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RiskMain_RiskTypeInside_PositionGuid_RiskTypeInside_Fkey",
                table: "RiskMain",
                columns: new[] { "PositionGuid", "RiskTypeInside_Fkey" },
                principalTable: "RiskTypeInside",
                principalColumns: new[] { "PositionGuid", "RiskTypeInside_Pkey" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RiskMain_RiskType_PositionGuid_RiskType_Fkey",
                table: "RiskMain",
                columns: new[] { "PositionGuid", "RiskType_Fkey" },
                principalTable: "RiskType",
                principalColumns: new[] { "PositionGuid", "Id" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Tbl_Probability_VentureColumnName_PositionGuid_VentureColumnNameId",
                table: "Tbl_Probability",
                columns: new[] { "PositionGuid", "VentureColumnNameId" },
                principalTable: "VentureColumnName",
                principalColumns: new[] { "PositionGuid", "Id" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TblConvertRisk_RiskHdr_PositionGuid_RiskHdr_Fkey",
                table: "TblConvertRisk",
                columns: new[] { "PositionGuid", "RiskHdr_Fkey" },
                principalTable: "RiskHdr",
                principalColumns: new[] { "PositionGuid", "RiskHdr_Pkey" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Venture_FlwProcessBox_PositionGuid_FlwProcessBox_Fkey",
                table: "Venture",
                columns: new[] { "PositionGuid", "FlwProcessBox_Fkey" },
                principalTable: "FlwProcessBox",
                principalColumns: new[] { "PositionGuid", "FlwProcessBox_Pkey" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Venture_Impact_PositionGuid_Impact_Fkey",
                table: "Venture",
                columns: new[] { "PositionGuid", "Impact_Fkey" },
                principalTable: "Impact",
                principalColumns: new[] { "PositionGuid", "Impact_Pkey" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Venture_ProcessDorehHdr_PositionGuid_ProcessDorehHdr_Fkey",
                table: "Venture",
                columns: new[] { "PositionGuid", "ProcessDorehHdr_Fkey" },
                principalTable: "ProcessDorehHdr",
                principalColumns: new[] { "PositionGuid", "ProcessDorehHdr_Pkey" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Venture_RiskTypeInside_PositionGuid_RiskTypeInside_Fkey",
                table: "Venture",
                columns: new[] { "PositionGuid", "RiskTypeInside_Fkey" },
                principalTable: "RiskTypeInside",
                principalColumns: new[] { "PositionGuid", "RiskTypeInside_Pkey" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Venture_VenturePeriod_PositionGuid_Period_Fkey",
                table: "Venture",
                columns: new[] { "PositionGuid", "Period_Fkey" },
                principalTable: "VenturePeriod",
                principalColumns: new[] { "PositionGuid", "VenturePeriod_Pkey" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Venture_VentureResponse_PositionGuid_VentureResponse_Fkey",
                table: "Venture",
                columns: new[] { "PositionGuid", "VentureResponse_Fkey" },
                principalTable: "VentureResponse",
                principalColumns: new[] { "PositionGuid", "VentureResponse_Pkey" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_VentureAgent_RiskTypeInside_PositionGuid_AgentRiskTypeInsideId",
                table: "VentureAgent",
                columns: new[] { "PositionGuid", "AgentRiskTypeInsideId" },
                principalTable: "RiskTypeInside",
                principalColumns: new[] { "PositionGuid", "RiskTypeInside_Pkey" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_VentureAgent_Venture_PositionGuid_Venture_Fkey",
                table: "VentureAgent",
                columns: new[] { "PositionGuid", "Venture_Fkey" },
                principalTable: "Venture",
                principalColumns: new[] { "PositionGuid", "Venture_Pkey" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_VentureAnalize_AffectDomain_PositionGuid_AffectDomainId",
                table: "VentureAnalize",
                columns: new[] { "PositionGuid", "AffectDomainId" },
                principalTable: "AffectDomain",
                principalColumns: new[] { "PositionGuid", "AffectDomainId" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_VentureAnalize_Compatibility_PositionGuid_Compatibility_Fkey",
                table: "VentureAnalize",
                columns: new[] { "PositionGuid", "Compatibility_Fkey" },
                principalTable: "Compatibility",
                principalColumns: new[] { "PositionGuid", "Compatibility_Pkey" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_VentureAnalize_Complexity_PositionGuid_Complexity_Fkey",
                table: "VentureAnalize",
                columns: new[] { "PositionGuid", "Complexity_Fkey" },
                principalTable: "Complexity",
                principalColumns: new[] { "PositionGuid", "Complexity_Pkey" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_VentureAnalize_DominoAffect_PositionGuid_DominoAffectId",
                table: "VentureAnalize",
                columns: new[] { "PositionGuid", "DominoAffectId" },
                principalTable: "DominoAffect",
                principalColumns: new[] { "PositionGuid", "DominoAffectId" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_VentureAnalize_Durance_PositionGuid_Durance_Fkey",
                table: "VentureAnalize",
                columns: new[] { "PositionGuid", "Durance_Fkey" },
                principalTable: "Durance",
                principalColumns: new[] { "PositionGuid", "Durance_Pkey" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_VentureAnalize_FlwProcessBox_PositionGuid_FlwProcessBox_Fkey",
                table: "VentureAnalize",
                columns: new[] { "PositionGuid", "FlwProcessBox_Fkey" },
                principalTable: "FlwProcessBox",
                principalColumns: new[] { "PositionGuid", "FlwProcessBox_Pkey" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_VentureAnalize_Imediacy_PositionGuid_Imediacy_Fkey",
                table: "VentureAnalize",
                columns: new[] { "PositionGuid", "Imediacy_Fkey" },
                principalTable: "Imediacy",
                principalColumns: new[] { "PositionGuid", "Imediacy_Pkey" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_VentureAnalize_Impact_PositionGuid_Impact_Fkey",
                table: "VentureAnalize",
                columns: new[] { "PositionGuid", "Impact_Fkey" },
                principalTable: "Impact",
                principalColumns: new[] { "PositionGuid", "Impact_Pkey" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_VentureAnalize_Intensity_PositionGuid_Intensity_Fkey",
                table: "VentureAnalize",
                columns: new[] { "PositionGuid", "Intensity_Fkey" },
                principalTable: "Intensity",
                principalColumns: new[] { "PositionGuid", "Intensity_Pkey" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_VentureAnalize_ProcessDorehHdr_PositionGuid_ProcessDorehHdr_Fkey",
                table: "VentureAnalize",
                columns: new[] { "PositionGuid", "ProcessDorehHdr_Fkey" },
                principalTable: "ProcessDorehHdr",
                principalColumns: new[] { "PositionGuid", "ProcessDorehHdr_Pkey" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_VentureAnalize_Tbl_Probability_PositionGuid_TblProbability_Fkey",
                table: "VentureAnalize",
                columns: new[] { "PositionGuid", "TblProbability_Fkey" },
                principalTable: "Tbl_Probability",
                principalColumns: new[] { "PositionGuid", "Probability_Pkey" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_VentureAnalize_VenturePeriod_PositionGuid_VenturePeriod_Fkey",
                table: "VentureAnalize",
                columns: new[] { "PositionGuid", "VenturePeriod_Fkey" },
                principalTable: "VenturePeriod",
                principalColumns: new[] { "PositionGuid", "VenturePeriod_Pkey" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_VentureAnalize_Venture_PositionGuid_Venture_Fkey",
                table: "VentureAnalize",
                columns: new[] { "PositionGuid", "Venture_Fkey" },
                principalTable: "Venture",
                principalColumns: new[] { "PositionGuid", "Venture_Pkey" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_VentureColumnName_TblForms_PositionGuid_TblFormsId",
                table: "VentureColumnName",
                columns: new[] { "PositionGuid", "TblFormsId" },
                principalTable: "TblForms",
                principalColumns: new[] { "PositionGuid", "TblForms_Pkey" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_VentureControli_TblForms_PositionGuid_TblFormsId",
                table: "VentureControli",
                columns: new[] { "PositionGuid", "TblFormsId" },
                principalTable: "TblForms",
                principalColumns: new[] { "PositionGuid", "TblForms_Pkey" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_VentureControli_VentureControliState_PositionGuid_VentureControliState_Fkey",
                table: "VentureControli",
                columns: new[] { "PositionGuid", "VentureControliState_Fkey" },
                principalTable: "VentureControliState",
                principalColumns: new[] { "PositionGuid", "VentureControliState_Pkey" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_VentureControli_VentureControliType_PositionGuid_VentureControliType_Fkey",
                table: "VentureControli",
                columns: new[] { "PositionGuid", "VentureControliType_Fkey" },
                principalTable: "VentureControliType",
                principalColumns: new[] { "PositionGuid", "VentureControliType_Pkey" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_VentureControli_Venture_PositionGuid_Venture_Fkey",
                table: "VentureControli",
                columns: new[] { "PositionGuid", "Venture_Fkey" },
                principalTable: "Venture",
                principalColumns: new[] { "PositionGuid", "Venture_Pkey" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_VentureMerge_FlwProcessBox_PositionGuid_lastFlwProcBox_Fkey",
                table: "VentureMerge",
                columns: new[] { "PositionGuid", "lastFlwProcBox_Fkey" },
                principalTable: "FlwProcessBox",
                principalColumns: new[] { "PositionGuid", "FlwProcessBox_Pkey" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_VentureMerge_Venture_PositionGuid_VentureMerge_Fkey",
                table: "VentureMerge",
                columns: new[] { "PositionGuid", "VentureMerge_Fkey" },
                principalTable: "Venture",
                principalColumns: new[] { "PositionGuid", "Venture_Pkey" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_VentureMerge_Venture_PositionGuid_Venture_Fkey",
                table: "VentureMerge",
                columns: new[] { "PositionGuid", "Venture_Fkey" },
                principalTable: "Venture",
                principalColumns: new[] { "PositionGuid", "Venture_Pkey" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_VenturePositive_RiskTypeInside_PositionGuid_PositiveRiskTypeInsideId",
                table: "VenturePositive",
                columns: new[] { "PositionGuid", "PositiveRiskTypeInsideId" },
                principalTable: "RiskTypeInside",
                principalColumns: new[] { "PositionGuid", "RiskTypeInside_Pkey" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_VenturePositive_Venture_PositionGuid_Venture_Fkey",
                table: "VenturePositive",
                columns: new[] { "PositionGuid", "Venture_Fkey" },
                principalTable: "Venture",
                principalColumns: new[] { "PositionGuid", "Venture_Pkey" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_VentureStrategyImpact_StraImpactItem_PositionGuid_ImpactItemId",
                table: "VentureStrategyImpact",
                columns: new[] { "PositionGuid", "ImpactItemId" },
                principalTable: "StraImpactItem",
                principalColumns: new[] { "PositionGuid", "Id" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_VentureStrategyImpact_Strategies_PositionGuid_StrategyId",
                table: "VentureStrategyImpact",
                columns: new[] { "PositionGuid", "StrategyId" },
                principalTable: "Strategies",
                principalColumns: new[] { "PositionGuid", "Id" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_VentureStrategyImpact_Venture_PositionGuid_VentureId",
                table: "VentureStrategyImpact",
                columns: new[] { "PositionGuid", "VentureId" },
                principalTable: "Venture",
                principalColumns: new[] { "PositionGuid", "Venture_Pkey" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_WorkFlow_FlwProcessBox_PositionGuid_FlwProcessBox_Fkey",
                table: "WorkFlow",
                columns: new[] { "PositionGuid", "FlwProcessBox_Fkey" },
                principalTable: "FlwProcessBox",
                principalColumns: new[] { "PositionGuid", "FlwProcessBox_Pkey" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_WorkFlow_TblForms_PositionGuid_TblForms_Fkey",
                table: "WorkFlow",
                columns: new[] { "PositionGuid", "TblForms_Fkey" },
                principalTable: "TblForms",
                principalColumns: new[] { "PositionGuid", "TblForms_Pkey" },
                onDelete: ReferentialAction.Restrict);
        }
    }
}
