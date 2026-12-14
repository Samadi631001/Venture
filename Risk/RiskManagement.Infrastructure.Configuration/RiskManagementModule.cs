using Epc.Domain;
using Epc.Application.Command;
using Epc.Application.Query;
using RiskManagement.Infrastructure.Persistence;
using RiskManagement.Presentation.Facade.Contracts.FormDefinition;
using RiskManagement.Presentation.Facade.Contracts.ProcessPeriod;
using RiskManagement.Presentation.Facade.Contracts.ProcessStep;
using RiskManagement.Presentation.Facade.Contracts.EnvironmentalAssessmentDetail;
using RiskManagement.Presentation.Facade.Contracts.EnvironmentalParameter;
using RiskManagement.Presentation.Facade.Contracts.EnvironmentalActivity;
using RiskManagement.Presentation.Facade.Contracts.EnvironmentalMeasurement;
using RiskManagement.Presentation.Facade.Contracts.Impact;
using RiskManagement.Presentation.Facade.Contracts.VentureAnalysis;
using RiskManagement.Presentation.Facade.Contracts.VentureProbability;
using RiskManagement.Presentation.Facade.Contracts.Urgency;
using RiskManagement.Presentation.Facade.Contracts.Duration;
using RiskManagement.Presentation.Facade.Contracts.Intensity;
using RiskManagement.Presentation.Facade.Contracts.Compatibility;
using RiskManagement.Presentation.Facade.Contracts.Complexity;
using RiskManagement.Presentation.Facade.Contracts.DominoEffect;
using RiskManagement.Presentation.Facade.Contracts.VenturePeriod;
using RiskManagement.Presentation.Facade.Contracts.VentureColumn;
using RiskManagement.Presentation.Facade.Contracts.ImpactScope;
using RiskManagement.Presentation.Facade.Contracts.Venture;
using RiskManagement.Presentation.Facade.Contracts.VentureRelation;
using RiskManagement.Presentation.Facade.Contracts.VentureControl;
using RiskManagement.Presentation.Facade.Contracts.VentureControlStatus;
using RiskManagement.Presentation.Facade.Contracts.VentureControlType;
using RiskManagement.Presentation.Facade.Contracts.VentureResponsibility;
using RiskManagement.Presentation.Facade.Contracts.VentureResponsibleUnit;
using RiskManagement.Presentation.Facade.Contracts.InternalRiskType;
using RiskManagement.Presentation.Facade.Contracts.VentureResponse;
using RiskManagement.Presentation.Facade.Contracts.VentureMerge;
using RiskManagement.Presentation.Facade.Contracts.RiskStrategy;
using RiskManagement.Presentation.Facade.Contracts.StrategyImpactItem;
using RiskManagement.Presentation.Facade.Contracts.VentureStrategyImpact;
using RiskManagement.Presentation.Facade.Contracts.RiskRecord;
using RiskManagement.Presentation.Facade.Contracts.EnvironmentalAssessment;
using RiskManagement.Presentation.Facade.Contracts.RiskIdentification;
using RiskManagement.Presentation.Facade.Contracts.Approach;
using RiskManagement.Presentation.Facade.Contracts.RiskSeverity;
using RiskManagement.Presentation.Facade.Contracts.RiskGrade;
using RiskManagement.Presentation.Facade.Contracts.RiskDetail;
using RiskManagement.Presentation.Facade.Contracts.RiskAnalysis;
using RiskManagement.Presentation.Facade.Contracts.Workflow;
using RiskManagement.Presentation.Facade.Contracts.HazardType;
using RiskManagement.Presentation.Facade.Contracts.JobHazard;
using RiskManagement.Presentation.Facade.Contracts.RiskHeader;
using RiskManagement.Presentation.Facade.Contracts.RiskConversion;
using RiskManagement.Presentation.Facade.Contracts.JobHazardAnalysis;
using RiskManagement.Presentation.Facade.Contracts.JobHazardPeriod;
using RiskManagement.Presentation.Facade.Contracts.RiskFormPermission;
using RiskManagement.Presentation.Facade.Contracts.ControlDetail;
using RiskManagement.Presentation.Facade.Contracts.ControlHeader;
using RiskManagement.Presentation.Facade.Contracts.ImportField;
using RiskManagement.Presentation.Facade.Contracts.EnvironmentalEffect;
using RiskManagement.Presentation.Facade.Contracts.EnvironmentalEffectLink;
using RiskManagement.Presentation.Facade.Contracts.EnvironmentalAspect;
using RiskManagement.Presentation.Facade.Contracts.EnvironmentalAspectDefault;
using RiskManagement.Presentation.Facade.Contracts.EnvironmentalTemplateActivity;
using RiskManagement.Presentation.Facade.Contracts.EnvironmentalTemplateAspect;
using RiskManagement.Presentation.Facade.Contracts.EnvironmentalTemplateUnit;
using RiskManagement.Presentation.Facade.Contracts.ImportLayout;
using RiskManagement.Presentation.Facade.Contracts.IdentificationControlComment;
using RiskManagement.Presentation.Facade.Contracts.IdentificationManagementComment;
using RiskManagement.Presentation.Facade.Contracts.JobHazardFactor;
using RiskManagement.Presentation.Facade.Contracts.RiskMitigationAction;
using RiskManagement.Presentation.Facade.Contracts.RiskAnalysisLog;
using RiskManagement.Presentation.Facade.Contracts.RiskControl;
using RiskManagement.Presentation.Facade.Contracts.RiskAssessmentForm;
using RiskManagement.Presentation.Facade.Contracts.VentureAgent;
using RiskManagement.Presentation.Facade.Contracts.VenturePositiveFactor;
using Autofac;
using Microsoft.EntityFrameworkCore;
using RiskManagement.Application;
using RiskManagement.Infrastructure.Query;
using RiskManagement.Infrastructure.Persistence.Repository;
using RiskManagement.Domain.RiskTypeAgg.Service;
using RiskManagement.Presentation.Facade.Command;
using RiskManagement.Presentation.Facade.Query;
using RiskManagement.Presentation.Facade.Contracts.RiskType;
using RiskManagement.Presentation.Facade.Contracts.Probability;
using RiskManagement.Presentation.Facade.Contracts.Consequence;
using RiskManagement.Presentation.Facade.Contracts.Security;
namespace RiskManagement.Infrastructure.Configuration;

public sealed class RiskManagementModule(string connectionString, Domain.WorkflowAgg.WorkflowRoute[]? routes = null) : Module
{
    protected override void Load(ContainerBuilder builder)
    {
        builder.RegisterInstance(new Domain.WorkflowAgg.WorkflowRoutes(routes ?? []));
        builder.RegisterType<ActingIdentityResolver>().InstancePerLifetimeScope();
        builder.RegisterType<PositionContext>().AsSelf().As<IPositionContext>().As<IFacadePermissionGuard>().InstancePerLifetimeScope();
        var repositoryAssembly = typeof(RiskTypeRepository).Assembly;
        builder.RegisterAssemblyTypes(repositoryAssembly)
            .AsClosedTypesOf(typeof(IRepository<,>))
            .InstancePerLifetimeScope();

        var domainServiceAssembly = typeof(RiskTypeService).Assembly;
        builder.RegisterAssemblyTypes(domainServiceAssembly)
            .Where(t => t.Name.EndsWith("Service"))
            .AsImplementedInterfaces();

        var commandHandlersAssembly = typeof(RiskTypeCommandHandler).Assembly;
        builder.RegisterAssemblyTypes(commandHandlersAssembly)
            .AsClosedTypesOf(typeof(ICommandHandler<>))
            .InstancePerLifetimeScope();

        builder.RegisterAssemblyTypes(commandHandlersAssembly)
            .AsClosedTypesOf(typeof(ICommandHandler<,>))
            .InstancePerLifetimeScope();
        builder.RegisterAssemblyTypes(commandHandlersAssembly)
            .AsClosedTypesOf(typeof(ICommandHandlerAsync<>))
            .InstancePerLifetimeScope();

        builder.RegisterAssemblyTypes(commandHandlersAssembly)
            .AsClosedTypesOf(typeof(ICommandHandlerAsync<,>))
            .InstancePerLifetimeScope();
        var queryHandlerAssembly = typeof(RiskTypeQueryHandler).Assembly;
        builder.RegisterAssemblyTypes(queryHandlerAssembly)
            .AsClosedTypesOf(typeof(IQueryHandler<>))
            .InstancePerDependency();

        builder.RegisterAssemblyTypes(queryHandlerAssembly)
            .AsClosedTypesOf(typeof(IQueryHandlerAsync<>))
            .InstancePerDependency();

        builder.RegisterAssemblyTypes(queryHandlerAssembly)
            .AsClosedTypesOf(typeof(IQueryHandler<,>))
            .InstancePerDependency();

        builder.RegisterAssemblyTypes(queryHandlerAssembly)
            .AsClosedTypesOf(typeof(IQueryHandlerAsync<,>))
            .InstancePerDependency();

        builder.Register(c => new RiskManagementCommandContext(
            new DbContextOptionsBuilder<RiskManagementCommandContext>().UseSqlServer(connectionString).Options, c.Resolve<IPositionContext>()))
            .AsSelf().As<DbContext>().InstancePerLifetimeScope();
        builder.Register(c => new RiskManagementQueryContext(
            new DbContextOptionsBuilder<RiskManagementQueryContext>().UseSqlServer(connectionString).Options, c.Resolve<IPositionContext>()))
            .AsSelf().InstancePerDependency();
        Guard<IRiskTypeCommandFacade, RiskTypeCommandFacade>(builder);
        Guard<IRiskTypeQueryFacade, RiskTypeQueryFacade>(builder);
        Guard<IProbabilityCommandFacade, ProbabilityCommandFacade>(builder);
        Guard<IProbabilityQueryFacade, ProbabilityQueryFacade>(builder);
        Guard<IConsequenceCommandFacade, ConsequenceCommandFacade>(builder);
        Guard<IConsequenceQueryFacade, ConsequenceQueryFacade>(builder);
        Guard<IFormDefinitionQueryFacade, FormDefinitionQueryFacade>(builder);
        Guard<IFormDefinitionCommandFacade, FormDefinitionCommandFacade>(builder);
        Guard<IProcessPeriodQueryFacade, ProcessPeriodQueryFacade>(builder);
        Guard<IProcessPeriodCommandFacade, ProcessPeriodCommandFacade>(builder);
        Guard<IProcessStepQueryFacade, ProcessStepQueryFacade>(builder);
        Guard<IProcessStepCommandFacade, ProcessStepCommandFacade>(builder);
        Guard<IEnvironmentalAssessmentDetailQueryFacade, EnvironmentalAssessmentDetailQueryFacade>(builder);
        Guard<IEnvironmentalAssessmentDetailCommandFacade, EnvironmentalAssessmentDetailCommandFacade>(builder);
        Guard<IEnvironmentalParameterQueryFacade, EnvironmentalParameterQueryFacade>(builder);
        Guard<IEnvironmentalParameterCommandFacade, EnvironmentalParameterCommandFacade>(builder);
        Guard<IEnvironmentalActivityQueryFacade, EnvironmentalActivityQueryFacade>(builder);
        Guard<IEnvironmentalActivityCommandFacade, EnvironmentalActivityCommandFacade>(builder);
        Guard<IEnvironmentalMeasurementQueryFacade, EnvironmentalMeasurementQueryFacade>(builder);
        Guard<IEnvironmentalMeasurementCommandFacade, EnvironmentalMeasurementCommandFacade>(builder);
        Guard<IImpactQueryFacade, ImpactQueryFacade>(builder);
        Guard<IImpactCommandFacade, ImpactCommandFacade>(builder);
        Guard<IVentureAnalysisQueryFacade, VentureAnalysisQueryFacade>(builder);
        Guard<IVentureAnalysisCommandFacade, VentureAnalysisCommandFacade>(builder);
        Guard<IVentureProbabilityQueryFacade, VentureProbabilityQueryFacade>(builder);
        Guard<IVentureProbabilityCommandFacade, VentureProbabilityCommandFacade>(builder);
        Guard<IUrgencyQueryFacade, UrgencyQueryFacade>(builder);
        Guard<IUrgencyCommandFacade, UrgencyCommandFacade>(builder);
        Guard<IDurationQueryFacade, DurationQueryFacade>(builder);
        Guard<IDurationCommandFacade, DurationCommandFacade>(builder);
        Guard<IIntensityQueryFacade, IntensityQueryFacade>(builder);
        Guard<IIntensityCommandFacade, IntensityCommandFacade>(builder);
        Guard<ICompatibilityQueryFacade, CompatibilityQueryFacade>(builder);
        Guard<ICompatibilityCommandFacade, CompatibilityCommandFacade>(builder);
        Guard<IComplexityQueryFacade, ComplexityQueryFacade>(builder);
        Guard<IComplexityCommandFacade, ComplexityCommandFacade>(builder);
        Guard<IDominoEffectQueryFacade, DominoEffectQueryFacade>(builder);
        Guard<IDominoEffectCommandFacade, DominoEffectCommandFacade>(builder);
        Guard<IVenturePeriodQueryFacade, VenturePeriodQueryFacade>(builder);
        Guard<IVenturePeriodCommandFacade, VenturePeriodCommandFacade>(builder);
        Guard<IVentureColumnQueryFacade, VentureColumnQueryFacade>(builder);
        Guard<IVentureColumnCommandFacade, VentureColumnCommandFacade>(builder);
        Guard<IImpactScopeQueryFacade, ImpactScopeQueryFacade>(builder);
        Guard<IImpactScopeCommandFacade, ImpactScopeCommandFacade>(builder);
        Guard<IVentureQueryFacade, VentureQueryFacade>(builder);
        Guard<IVentureCommandFacade, VentureCommandFacade>(builder);
        Guard<IVentureRelationQueryFacade, VentureRelationQueryFacade>(builder);
        Guard<IVentureRelationCommandFacade, VentureRelationCommandFacade>(builder);
        Guard<IVentureControlQueryFacade, VentureControlQueryFacade>(builder);
        Guard<IVentureControlCommandFacade, VentureControlCommandFacade>(builder);
        Guard<IVentureControlStatusQueryFacade, VentureControlStatusQueryFacade>(builder);
        Guard<IVentureControlStatusCommandFacade, VentureControlStatusCommandFacade>(builder);
        Guard<IVentureControlTypeQueryFacade, VentureControlTypeQueryFacade>(builder);
        Guard<IVentureControlTypeCommandFacade, VentureControlTypeCommandFacade>(builder);
        Guard<IVentureResponsibilityQueryFacade, VentureResponsibilityQueryFacade>(builder);
        Guard<IVentureResponsibilityCommandFacade, VentureResponsibilityCommandFacade>(builder);
        Guard<IVentureResponsibleUnitQueryFacade, VentureResponsibleUnitQueryFacade>(builder);
        Guard<IVentureResponsibleUnitCommandFacade, VentureResponsibleUnitCommandFacade>(builder);
        Guard<IInternalRiskTypeQueryFacade, InternalRiskTypeQueryFacade>(builder);
        Guard<IInternalRiskTypeCommandFacade, InternalRiskTypeCommandFacade>(builder);
        Guard<IVentureResponseQueryFacade, VentureResponseQueryFacade>(builder);
        Guard<IVentureResponseCommandFacade, VentureResponseCommandFacade>(builder);
        Guard<IVentureMergeQueryFacade, VentureMergeQueryFacade>(builder);
        Guard<IVentureMergeCommandFacade, VentureMergeCommandFacade>(builder);
        Guard<IRiskStrategyQueryFacade, RiskStrategyQueryFacade>(builder);
        Guard<IRiskStrategyCommandFacade, RiskStrategyCommandFacade>(builder);
        Guard<IStrategyImpactItemQueryFacade, StrategyImpactItemQueryFacade>(builder);
        Guard<IStrategyImpactItemCommandFacade, StrategyImpactItemCommandFacade>(builder);
        Guard<IVentureStrategyImpactQueryFacade, VentureStrategyImpactQueryFacade>(builder);
        Guard<IVentureStrategyImpactCommandFacade, VentureStrategyImpactCommandFacade>(builder);
        Guard<IRiskRecordQueryFacade, RiskRecordQueryFacade>(builder);
        Guard<IRiskRecordCommandFacade, RiskRecordCommandFacade>(builder);
        Guard<IEnvironmentalAssessmentQueryFacade, EnvironmentalAssessmentQueryFacade>(builder);
        Guard<IEnvironmentalAssessmentCommandFacade, EnvironmentalAssessmentCommandFacade>(builder);
        Guard<IRiskIdentificationQueryFacade, RiskIdentificationQueryFacade>(builder);
        Guard<IRiskIdentificationCommandFacade, RiskIdentificationCommandFacade>(builder);
        Guard<IApproachQueryFacade, ApproachQueryFacade>(builder);
        Guard<IApproachCommandFacade, ApproachCommandFacade>(builder);
        Guard<IRiskSeverityQueryFacade, RiskSeverityQueryFacade>(builder);
        Guard<IRiskSeverityCommandFacade, RiskSeverityCommandFacade>(builder);
        Guard<IRiskGradeQueryFacade, RiskGradeQueryFacade>(builder);
        Guard<IRiskGradeCommandFacade, RiskGradeCommandFacade>(builder);
        Guard<IRiskDetailQueryFacade, RiskDetailQueryFacade>(builder);
        Guard<IRiskDetailCommandFacade, RiskDetailCommandFacade>(builder);
        Guard<IRiskAnalysisQueryFacade, RiskAnalysisQueryFacade>(builder);
        Guard<IRiskAnalysisCommandFacade, RiskAnalysisCommandFacade>(builder);
        Guard<IWorkflowQueryFacade, WorkflowQueryFacade>(builder);
        Guard<IWorkflowCommandFacade, WorkflowCommandFacade>(builder);
        Guard<IHazardTypeQueryFacade, HazardTypeQueryFacade>(builder);
        Guard<IHazardTypeCommandFacade, HazardTypeCommandFacade>(builder);
        Guard<IJobHazardQueryFacade, JobHazardQueryFacade>(builder);
        Guard<IJobHazardCommandFacade, JobHazardCommandFacade>(builder);
        Guard<IRiskHeaderQueryFacade, RiskHeaderQueryFacade>(builder);
        Guard<IRiskHeaderCommandFacade, RiskHeaderCommandFacade>(builder);
        Guard<IRiskConversionQueryFacade, RiskConversionQueryFacade>(builder);
        Guard<IRiskConversionCommandFacade, RiskConversionCommandFacade>(builder);
        Guard<IJobHazardAnalysisQueryFacade, JobHazardAnalysisQueryFacade>(builder);
        Guard<IJobHazardAnalysisCommandFacade, JobHazardAnalysisCommandFacade>(builder);
        Guard<IJobHazardPeriodQueryFacade, JobHazardPeriodQueryFacade>(builder);
        Guard<IJobHazardPeriodCommandFacade, JobHazardPeriodCommandFacade>(builder);
        Guard<IRiskFormPermissionQueryFacade, RiskFormPermissionQueryFacade>(builder);
        Guard<IRiskFormPermissionCommandFacade, RiskFormPermissionCommandFacade>(builder);
        Guard<IControlDetailQueryFacade, ControlDetailQueryFacade>(builder);
        Guard<IControlDetailCommandFacade, ControlDetailCommandFacade>(builder);
        Guard<IControlHeaderQueryFacade, ControlHeaderQueryFacade>(builder);
        Guard<IControlHeaderCommandFacade, ControlHeaderCommandFacade>(builder);
        Guard<IImportFieldQueryFacade, ImportFieldQueryFacade>(builder);
        Guard<IImportFieldCommandFacade, ImportFieldCommandFacade>(builder);
        Guard<IEnvironmentalEffectQueryFacade, EnvironmentalEffectQueryFacade>(builder);
        Guard<IEnvironmentalEffectCommandFacade, EnvironmentalEffectCommandFacade>(builder);
        Guard<IEnvironmentalEffectLinkQueryFacade, EnvironmentalEffectLinkQueryFacade>(builder);
        Guard<IEnvironmentalEffectLinkCommandFacade, EnvironmentalEffectLinkCommandFacade>(builder);
        Guard<IEnvironmentalAspectQueryFacade, EnvironmentalAspectQueryFacade>(builder);
        Guard<IEnvironmentalAspectCommandFacade, EnvironmentalAspectCommandFacade>(builder);
        Guard<IEnvironmentalAspectDefaultQueryFacade, EnvironmentalAspectDefaultQueryFacade>(builder);
        Guard<IEnvironmentalAspectDefaultCommandFacade, EnvironmentalAspectDefaultCommandFacade>(builder);
        Guard<IEnvironmentalTemplateActivityQueryFacade, EnvironmentalTemplateActivityQueryFacade>(builder);
        Guard<IEnvironmentalTemplateActivityCommandFacade, EnvironmentalTemplateActivityCommandFacade>(builder);
        Guard<IEnvironmentalTemplateAspectQueryFacade, EnvironmentalTemplateAspectQueryFacade>(builder);
        Guard<IEnvironmentalTemplateAspectCommandFacade, EnvironmentalTemplateAspectCommandFacade>(builder);
        Guard<IEnvironmentalTemplateUnitQueryFacade, EnvironmentalTemplateUnitQueryFacade>(builder);
        Guard<IEnvironmentalTemplateUnitCommandFacade, EnvironmentalTemplateUnitCommandFacade>(builder);
        Guard<IImportLayoutQueryFacade, ImportLayoutQueryFacade>(builder);
        Guard<IImportLayoutCommandFacade, ImportLayoutCommandFacade>(builder);
        Guard<IIdentificationControlCommentQueryFacade, IdentificationControlCommentQueryFacade>(builder);
        Guard<IIdentificationControlCommentCommandFacade, IdentificationControlCommentCommandFacade>(builder);
        Guard<IIdentificationManagementCommentQueryFacade, IdentificationManagementCommentQueryFacade>(builder);
        Guard<IIdentificationManagementCommentCommandFacade, IdentificationManagementCommentCommandFacade>(builder);
        Guard<IJobHazardFactorQueryFacade, JobHazardFactorQueryFacade>(builder);
        Guard<IJobHazardFactorCommandFacade, JobHazardFactorCommandFacade>(builder);
        Guard<IRiskMitigationActionQueryFacade, RiskMitigationActionQueryFacade>(builder);
        Guard<IRiskMitigationActionCommandFacade, RiskMitigationActionCommandFacade>(builder);
        Guard<IRiskAnalysisLogQueryFacade, RiskAnalysisLogQueryFacade>(builder);
        Guard<IRiskControlQueryFacade, RiskControlQueryFacade>(builder);
        Guard<IRiskControlCommandFacade, RiskControlCommandFacade>(builder);
        Guard<IRiskAssessmentFormQueryFacade, RiskAssessmentFormQueryFacade>(builder);
        Guard<IRiskAssessmentFormCommandFacade, RiskAssessmentFormCommandFacade>(builder);
        Guard<IVentureAgentQueryFacade, VentureAgentQueryFacade>(builder);
        Guard<IVentureAgentCommandFacade, VentureAgentCommandFacade>(builder);
        Guard<IVenturePositiveFactorQueryFacade, VenturePositiveFactorQueryFacade>(builder);
        Guard<IVenturePositiveFactorCommandFacade, VenturePositiveFactorCommandFacade>(builder);
    }

    private static void Guard<T, TImpl>(ContainerBuilder builder) where T : class where TImpl : class, T
    {
        builder.RegisterType<TImpl>().AsSelf().InstancePerLifetimeScope();
        builder.Register(c => PermissionGuardedProxy<T>.Wrap(c.Resolve<TImpl>(), c.Resolve<IFacadePermissionGuard>()))
            .As<T>().InstancePerLifetimeScope();
    }
}
