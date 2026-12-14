using Epc.Logging;
using Microsoft.EntityFrameworkCore;
using RiskManagement.Domain.ApproachAgg;
using RiskManagement.Domain.CompatibilityAgg;
using RiskManagement.Domain.ComplexityAgg;
using RiskManagement.Domain.ConsequenceAgg;
using RiskManagement.Domain.ControlDetailAgg;
using RiskManagement.Domain.ControlHeaderAgg;
using RiskManagement.Domain.DominoEffectAgg;
using RiskManagement.Domain.DurationAgg;
using RiskManagement.Domain.EnvironmentalActivityAgg;
using RiskManagement.Domain.EnvironmentalAspectAgg;
using RiskManagement.Domain.EnvironmentalAspectDefaultAgg;
using RiskManagement.Domain.EnvironmentalAssessmentAgg;
using RiskManagement.Domain.EnvironmentalAssessmentDetailAgg;
using RiskManagement.Domain.EnvironmentalEffectAgg;
using RiskManagement.Domain.EnvironmentalEffectLinkAgg;
using RiskManagement.Domain.EnvironmentalMeasurementAgg;
using RiskManagement.Domain.EnvironmentalParameterAgg;
using RiskManagement.Domain.EnvironmentalTemplateActivityAgg;
using RiskManagement.Domain.EnvironmentalTemplateAspectAgg;
using RiskManagement.Domain.EnvironmentalTemplateUnitAgg;
using RiskManagement.Domain.FormDefinitionAgg;
using RiskManagement.Domain.HazardTypeAgg;
using RiskManagement.Domain.IdentificationControlCommentAgg;
using RiskManagement.Domain.IdentificationManagementCommentAgg;
using RiskManagement.Domain.ImpactAgg;
using RiskManagement.Domain.ImpactScopeAgg;
using RiskManagement.Domain.ImportFieldAgg;
using RiskManagement.Domain.ImportLayoutAgg;
using RiskManagement.Domain.IntensityAgg;
using RiskManagement.Domain.InternalRiskTypeAgg;
using RiskManagement.Domain.JobHazardAgg;
using RiskManagement.Domain.JobHazardAnalysisAgg;
using RiskManagement.Domain.JobHazardFactorAgg;
using RiskManagement.Domain.JobHazardPeriodAgg;
using RiskManagement.Domain.ProbabilityAgg;
using RiskManagement.Domain.ProcessPeriodAgg;
using RiskManagement.Domain.ProcessStepAgg;
using RiskManagement.Domain.RiskAnalysisAgg;
using RiskManagement.Domain.RiskAnalysisLogAgg;
using RiskManagement.Domain.RiskAssessmentFormAgg;
using RiskManagement.Domain.RiskControlAgg;
using RiskManagement.Domain.RiskConversionAgg;
using RiskManagement.Domain.RiskDetailAgg;
using RiskManagement.Domain.RiskFormPermissionAgg;
using RiskManagement.Domain.RiskGradeAgg;
using RiskManagement.Domain.RiskHeaderAgg;
using RiskManagement.Domain.RiskIdentificationAgg;
using RiskManagement.Domain.RiskMitigationActionAgg;
using RiskManagement.Domain.RiskRecordAgg;
using RiskManagement.Domain.RiskSeverityAgg;
using RiskManagement.Domain.RiskStrategyAgg;
using RiskManagement.Domain.RiskTypeAgg;
using RiskManagement.Domain.StrategyImpactItemAgg;
using RiskManagement.Domain.UrgencyAgg;
using RiskManagement.Domain.VentureAgentAgg;
using RiskManagement.Domain.VentureAgg;
using RiskManagement.Domain.VentureAnalysisAgg;
using RiskManagement.Domain.VentureColumnAgg;
using RiskManagement.Domain.VentureControlAgg;
using RiskManagement.Domain.VentureControlStatusAgg;
using RiskManagement.Domain.VentureControlTypeAgg;
using RiskManagement.Domain.VentureMergeAgg;
using RiskManagement.Domain.VenturePeriodAgg;
using RiskManagement.Domain.VenturePositiveFactorAgg;
using RiskManagement.Domain.VentureProbabilityAgg;
using RiskManagement.Domain.VentureRelationAgg;
using RiskManagement.Domain.VentureResponseAgg;
using RiskManagement.Domain.VentureResponsibilityAgg;
using RiskManagement.Domain.VentureResponsibleUnitAgg;
using RiskManagement.Domain.VentureStrategyImpactAgg;
using RiskManagement.Domain.WorkflowAgg;

namespace RiskManagement.Infrastructure.Persistence;

public sealed partial class RiskManagementCommandContext(DbContextOptions<RiskManagementCommandContext> options, IPositionContext? position = null) : DbContext(options)
{
    private Guid CurrentPosition => position?.PositionGuid ?? Guid.Empty;

    public DbSet<OperationLog> OperationLogs { get; set; }
    public DbSet<FormDefinition> FormDefinitions { get; set; }
    public DbSet<ProcessPeriod> ProcessPeriods { get; set; }
    public DbSet<ProcessStep> ProcessSteps { get; set; }
    public DbSet<EnvironmentalAssessmentDetail> EnvironmentalAssessmentDetails { get; set; }
    public DbSet<EnvironmentalParameter> EnvironmentalParameters { get; set; }
    public DbSet<EnvironmentalActivity> EnvironmentalActivities { get; set; }
    public DbSet<EnvironmentalMeasurement> EnvironmentalMeasurements { get; set; }
    public DbSet<Impact> Impacts { get; set; }
    public DbSet<VentureAnalysis> VentureAnalyses { get; set; }
    public DbSet<VentureProbability> VentureProbabilities { get; set; }
    public DbSet<Urgency> Urgencies { get; set; }
    public DbSet<Duration> Durations { get; set; }
    public DbSet<Intensity> Intensities { get; set; }
    public DbSet<Compatibility> Compatibilities { get; set; }
    public DbSet<Complexity> Complexities { get; set; }
    public DbSet<DominoEffect> DominoEffects { get; set; }
    public DbSet<VenturePeriod> VenturePeriods { get; set; }
    public DbSet<VentureColumn> VentureColumns { get; set; }
    public DbSet<ImpactScope> ImpactScopes { get; set; }
    public DbSet<Venture> Ventures { get; set; }
    public DbSet<VentureRelation> VentureRelations { get; set; }
    public DbSet<VentureControl> VentureControls { get; set; }
    public DbSet<VentureControlStatus> VentureControlStatuses { get; set; }
    public DbSet<VentureControlType> VentureControlTypes { get; set; }
    public DbSet<VentureResponsibility> VentureResponsibilities { get; set; }
    public DbSet<VentureResponsibleUnit> VentureResponsibleUnits { get; set; }
    public DbSet<InternalRiskType> InternalRiskTypes { get; set; }
    public DbSet<VentureResponse> VentureResponses { get; set; }
    public DbSet<VentureMerge> VentureMerges { get; set; }
    public DbSet<RiskStrategy> RiskStrategies { get; set; }
    public DbSet<StrategyImpactItem> StrategyImpactItems { get; set; }
    public DbSet<VentureStrategyImpact> VentureStrategyImpacts { get; set; }
    public DbSet<RiskRecord> RiskRecords { get; set; }
    public DbSet<EnvironmentalAssessment> EnvironmentalAssessments { get; set; }
    public DbSet<RiskIdentification> RiskIdentifications { get; set; }
    public DbSet<Approach> Approaches { get; set; }
    public DbSet<RiskSeverity> RiskSeverities { get; set; }
    public DbSet<RiskGrade> RiskGrades { get; set; }
    public DbSet<RiskDetail> RiskDetails { get; set; }
    public DbSet<RiskAnalysis> RiskAnalyses { get; set; }
    public DbSet<Workflow> Workflows { get; set; }
    public DbSet<HazardType> HazardTypes { get; set; }
    public DbSet<JobHazard> JobHazards { get; set; }
    public DbSet<RiskHeader> RiskHeaders { get; set; }
    public DbSet<RiskConversion> RiskConversions { get; set; }
    public DbSet<JobHazardAnalysis> JobHazardAnalyses { get; set; }
    public DbSet<JobHazardPeriod> JobHazardPeriods { get; set; }
    public DbSet<RiskFormPermission> RiskFormPermissions { get; set; }
    public DbSet<ControlDetail> ControlDetails { get; set; }
    public DbSet<ControlHeader> ControlHeaders { get; set; }
    public DbSet<ImportField> ImportFields { get; set; }
    public DbSet<EnvironmentalEffect> EnvironmentalEffects { get; set; }
    public DbSet<EnvironmentalEffectLink> EnvironmentalEffectLinks { get; set; }
    public DbSet<EnvironmentalAspect> EnvironmentalAspects { get; set; }
    public DbSet<EnvironmentalAspectDefault> EnvironmentalAspectDefaults { get; set; }
    public DbSet<EnvironmentalTemplateActivity> EnvironmentalTemplateActivities { get; set; }
    public DbSet<EnvironmentalTemplateAspect> EnvironmentalTemplateAspects { get; set; }
    public DbSet<EnvironmentalTemplateUnit> EnvironmentalTemplateUnits { get; set; }
    public DbSet<ImportLayout> ImportLayouts { get; set; }
    public DbSet<IdentificationControlComment> IdentificationControlComments { get; set; }
    public DbSet<IdentificationManagementComment> IdentificationManagementComments { get; set; }
    public DbSet<JobHazardFactor> JobHazardFactors { get; set; }
    public DbSet<RiskMitigationAction> RiskMitigationActions { get; set; }
    public DbSet<RiskAnalysisLog> RiskAnalysisLogs { get; set; }
    public DbSet<RiskControl> RiskControls { get; set; }
    public DbSet<RiskAssessmentForm> RiskAssessmentForms { get; set; }
    public DbSet<VentureAgent> VentureAgents { get; set; }
    public DbSet<VenturePositiveFactor> VenturePositiveFactors { get; set; }
    public DbSet<RiskType> RiskTypes { get; set; }
    public DbSet<Probability> Probabilities { get; set; }
    public DbSet<Consequence> Consequences { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.ApplyConfigurationsFromAssembly(typeof(RiskManagementCommandContext).Assembly);
        ConfigurePositions(builder);
        base.OnModelCreating(builder);
    }

    private void ConfigurePositions(ModelBuilder builder)
    {
        builder.Entity<FormDefinition>().HasQueryFilter(x => CurrentPosition != Guid.Empty && x.PositionGuid == CurrentPosition);
        builder.Entity<ProcessPeriod>().HasQueryFilter(x => CurrentPosition != Guid.Empty && x.PositionGuid == CurrentPosition);
        builder.Entity<ProcessStep>().HasQueryFilter(x => CurrentPosition != Guid.Empty && x.PositionGuid == CurrentPosition);
        builder.Entity<EnvironmentalAssessmentDetail>().HasQueryFilter(x => CurrentPosition != Guid.Empty && x.PositionGuid == CurrentPosition);
        builder.Entity<EnvironmentalParameter>().HasQueryFilter(x => CurrentPosition != Guid.Empty && x.PositionGuid == CurrentPosition);
        builder.Entity<EnvironmentalActivity>().HasQueryFilter(x => CurrentPosition != Guid.Empty && x.PositionGuid == CurrentPosition);
        builder.Entity<EnvironmentalMeasurement>().HasQueryFilter(x => CurrentPosition != Guid.Empty && x.PositionGuid == CurrentPosition);
        builder.Entity<Impact>().HasQueryFilter(x => CurrentPosition != Guid.Empty && x.PositionGuid == CurrentPosition);
        builder.Entity<VentureAnalysis>().HasQueryFilter(x => CurrentPosition != Guid.Empty && x.PositionGuid == CurrentPosition);
        builder.Entity<VentureProbability>().HasQueryFilter(x => CurrentPosition != Guid.Empty && x.PositionGuid == CurrentPosition);
        builder.Entity<Urgency>().HasQueryFilter(x => CurrentPosition != Guid.Empty && x.PositionGuid == CurrentPosition);
        builder.Entity<Duration>().HasQueryFilter(x => CurrentPosition != Guid.Empty && x.PositionGuid == CurrentPosition);
        builder.Entity<Intensity>().HasQueryFilter(x => CurrentPosition != Guid.Empty && x.PositionGuid == CurrentPosition);
        builder.Entity<Compatibility>().HasQueryFilter(x => CurrentPosition != Guid.Empty && x.PositionGuid == CurrentPosition);
        builder.Entity<Complexity>().HasQueryFilter(x => CurrentPosition != Guid.Empty && x.PositionGuid == CurrentPosition);
        builder.Entity<DominoEffect>().HasQueryFilter(x => CurrentPosition != Guid.Empty && x.PositionGuid == CurrentPosition);
        builder.Entity<VenturePeriod>().HasQueryFilter(x => CurrentPosition != Guid.Empty && x.PositionGuid == CurrentPosition);
        builder.Entity<VentureColumn>().HasQueryFilter(x => CurrentPosition != Guid.Empty && x.PositionGuid == CurrentPosition);
        builder.Entity<ImpactScope>().HasQueryFilter(x => CurrentPosition != Guid.Empty && x.PositionGuid == CurrentPosition);
        builder.Entity<Venture>().HasQueryFilter(x => CurrentPosition != Guid.Empty && x.PositionGuid == CurrentPosition);
        builder.Entity<VentureRelation>().HasQueryFilter(x => CurrentPosition != Guid.Empty && x.PositionGuid == CurrentPosition);
        builder.Entity<VentureControl>().HasQueryFilter(x => CurrentPosition != Guid.Empty && x.PositionGuid == CurrentPosition);
        builder.Entity<VentureControlStatus>().HasQueryFilter(x => CurrentPosition != Guid.Empty && x.PositionGuid == CurrentPosition);
        builder.Entity<VentureControlType>().HasQueryFilter(x => CurrentPosition != Guid.Empty && x.PositionGuid == CurrentPosition);
        builder.Entity<VentureResponsibility>().HasQueryFilter(x => CurrentPosition != Guid.Empty && x.PositionGuid == CurrentPosition);
        builder.Entity<VentureResponsibleUnit>().HasQueryFilter(x => CurrentPosition != Guid.Empty && x.PositionGuid == CurrentPosition);
        builder.Entity<InternalRiskType>().HasQueryFilter(x => CurrentPosition != Guid.Empty && x.PositionGuid == CurrentPosition);
        builder.Entity<VentureResponse>().HasQueryFilter(x => CurrentPosition != Guid.Empty && x.PositionGuid == CurrentPosition);
        builder.Entity<VentureMerge>().HasQueryFilter(x => CurrentPosition != Guid.Empty && x.PositionGuid == CurrentPosition);
        builder.Entity<RiskStrategy>().HasQueryFilter(x => CurrentPosition != Guid.Empty && x.PositionGuid == CurrentPosition);
        builder.Entity<StrategyImpactItem>().HasQueryFilter(x => CurrentPosition != Guid.Empty && x.PositionGuid == CurrentPosition);
        builder.Entity<VentureStrategyImpact>().HasQueryFilter(x => CurrentPosition != Guid.Empty && x.PositionGuid == CurrentPosition);
        builder.Entity<RiskRecord>().HasQueryFilter(x => CurrentPosition != Guid.Empty && x.PositionGuid == CurrentPosition);
        builder.Entity<EnvironmentalAssessment>().HasQueryFilter(x => CurrentPosition != Guid.Empty && x.PositionGuid == CurrentPosition);
        builder.Entity<RiskIdentification>().HasQueryFilter(x => CurrentPosition != Guid.Empty && x.PositionGuid == CurrentPosition);
        builder.Entity<Approach>().HasQueryFilter(x => CurrentPosition != Guid.Empty && x.PositionGuid == CurrentPosition);
        builder.Entity<RiskSeverity>().HasQueryFilter(x => CurrentPosition != Guid.Empty && x.PositionGuid == CurrentPosition);
        builder.Entity<RiskGrade>().HasQueryFilter(x => CurrentPosition != Guid.Empty && x.PositionGuid == CurrentPosition);
        builder.Entity<RiskDetail>().HasQueryFilter(x => CurrentPosition != Guid.Empty && x.PositionGuid == CurrentPosition);
        builder.Entity<RiskAnalysis>().HasQueryFilter(x => CurrentPosition != Guid.Empty && x.PositionGuid == CurrentPosition);
        builder.Entity<Workflow>().HasQueryFilter(x => CurrentPosition != Guid.Empty && x.PositionGuid == CurrentPosition);
        builder.Entity<HazardType>().HasQueryFilter(x => CurrentPosition != Guid.Empty && x.PositionGuid == CurrentPosition);
        builder.Entity<JobHazard>().HasQueryFilter(x => CurrentPosition != Guid.Empty && x.PositionGuid == CurrentPosition);
        builder.Entity<RiskHeader>().HasQueryFilter(x => CurrentPosition != Guid.Empty && x.PositionGuid == CurrentPosition);
        builder.Entity<RiskConversion>().HasQueryFilter(x => CurrentPosition != Guid.Empty && x.PositionGuid == CurrentPosition);
        builder.Entity<JobHazardAnalysis>().HasQueryFilter(x => CurrentPosition != Guid.Empty && x.PositionGuid == CurrentPosition);
        builder.Entity<JobHazardPeriod>().HasQueryFilter(x => CurrentPosition != Guid.Empty && x.PositionGuid == CurrentPosition);
        builder.Entity<RiskFormPermission>().HasQueryFilter(x => CurrentPosition != Guid.Empty && x.PositionGuid == CurrentPosition);
        builder.Entity<ControlDetail>().HasQueryFilter(x => CurrentPosition != Guid.Empty && x.PositionGuid == CurrentPosition);
        builder.Entity<ControlHeader>().HasQueryFilter(x => CurrentPosition != Guid.Empty && x.PositionGuid == CurrentPosition);
        builder.Entity<ImportField>().HasQueryFilter(x => CurrentPosition != Guid.Empty && x.PositionGuid == CurrentPosition);
        builder.Entity<EnvironmentalEffect>().HasQueryFilter(x => CurrentPosition != Guid.Empty && x.PositionGuid == CurrentPosition);
        builder.Entity<EnvironmentalEffectLink>().HasQueryFilter(x => CurrentPosition != Guid.Empty && x.PositionGuid == CurrentPosition);
        builder.Entity<EnvironmentalAspect>().HasQueryFilter(x => CurrentPosition != Guid.Empty && x.PositionGuid == CurrentPosition);
        builder.Entity<EnvironmentalAspectDefault>().HasQueryFilter(x => CurrentPosition != Guid.Empty && x.PositionGuid == CurrentPosition);
        builder.Entity<EnvironmentalTemplateActivity>().HasQueryFilter(x => CurrentPosition != Guid.Empty && x.PositionGuid == CurrentPosition);
        builder.Entity<EnvironmentalTemplateAspect>().HasQueryFilter(x => CurrentPosition != Guid.Empty && x.PositionGuid == CurrentPosition);
        builder.Entity<EnvironmentalTemplateUnit>().HasQueryFilter(x => CurrentPosition != Guid.Empty && x.PositionGuid == CurrentPosition);
        builder.Entity<ImportLayout>().HasQueryFilter(x => CurrentPosition != Guid.Empty && x.PositionGuid == CurrentPosition);
        builder.Entity<IdentificationControlComment>().HasQueryFilter(x => CurrentPosition != Guid.Empty && x.PositionGuid == CurrentPosition);
        builder.Entity<IdentificationManagementComment>().HasQueryFilter(x => CurrentPosition != Guid.Empty && x.PositionGuid == CurrentPosition);
        builder.Entity<JobHazardFactor>().HasQueryFilter(x => CurrentPosition != Guid.Empty && x.PositionGuid == CurrentPosition);
        builder.Entity<RiskMitigationAction>().HasQueryFilter(x => CurrentPosition != Guid.Empty && x.PositionGuid == CurrentPosition);
        builder.Entity<RiskAnalysisLog>().HasQueryFilter(x => CurrentPosition != Guid.Empty && x.PositionGuid == CurrentPosition);
        builder.Entity<RiskControl>().HasQueryFilter(x => CurrentPosition != Guid.Empty && x.PositionGuid == CurrentPosition);
        builder.Entity<RiskAssessmentForm>().HasQueryFilter(x => CurrentPosition != Guid.Empty && x.PositionGuid == CurrentPosition);
        builder.Entity<VentureAgent>().HasQueryFilter(x => CurrentPosition != Guid.Empty && x.PositionGuid == CurrentPosition);
        builder.Entity<VenturePositiveFactor>().HasQueryFilter(x => CurrentPosition != Guid.Empty && x.PositionGuid == CurrentPosition);
    }

    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        ValidateScope();
        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
    {
        ValidateScope();
        return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }

    private void ValidateScope()
    {
        GuardWorkflowEdits();
        foreach (var entry in ChangeTracker.Entries().Where(e =>
            e.State is EntityState.Added or EntityState.Modified or EntityState.Deleted))
        {
            if (entry.Entity is not IPositionRecord record) continue;
            if (CurrentPosition == Guid.Empty) throw new UnauthorizedAccessException();
            if (transitionWrites.Contains(record)) continue;
            if (entry.State == EntityState.Added)
            {
                if (record.PositionGuid != Guid.Empty && record.PositionGuid != CurrentPosition)
                    throw new UnauthorizedAccessException();
                record.PositionGuid = CurrentPosition;
                record.Revision = 1;
                continue;
            }
            if (record.PositionGuid != CurrentPosition ||
                (Guid)entry.OriginalValues[nameof(record.PositionGuid)]! != CurrentPosition)
                throw new UnauthorizedAccessException();
            if (entry.State == EntityState.Modified)
                record.Revision = checked((long)entry.OriginalValues[nameof(record.Revision)]! + 1);
        }
    }
}
