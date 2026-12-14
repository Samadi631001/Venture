using RiskManagement.Domain.CompatibilityAgg;
using RiskManagement.Domain.ComplexityAgg;
using RiskManagement.Domain.DominoEffectAgg;
using RiskManagement.Domain.DurationAgg;
using RiskManagement.Domain.ImpactAgg;
using RiskManagement.Domain.ImpactScopeAgg;
using RiskManagement.Domain.IntensityAgg;
using RiskManagement.Domain.ProcessPeriodAgg;
using RiskManagement.Domain.ProcessStepAgg;
using RiskManagement.Domain.UrgencyAgg;
using RiskManagement.Domain.VentureAgg;
using RiskManagement.Domain.VenturePeriodAgg;
using RiskManagement.Domain.VentureProbabilityAgg;
using Epc.Domain;

namespace RiskManagement.Domain.VentureAnalysisAgg;

public class VentureAnalysis : AuditableAggregateRootBase<int>, IAggregateRoot, IPositionRecord
{
    public VentureAnalysis() { }

    public VentureAnalysis(Guid creator, Guid positionGuid) : base(creator)
    {
        PositionGuid = positionGuid;
    }

    public void Edit(Guid creator, VentureAnalysis values)
    {
        VentureId = values.VentureId;
        CreationDate = values.CreationDate;
        VentureProbabilityId = values.VentureProbabilityId;
        IntensityId = values.IntensityId;
        CompatibilityId = values.CompatibilityId;
        ComplexityId = values.ComplexityId;
        UrgencyId = values.UrgencyId;
        DurationId = values.DurationId;
        ImpactId = values.ImpactId;
        VenturePeriodId = values.VenturePeriodId;
        ProcessStepId = values.ProcessStepId;
        ProcessPeriodId = values.ProcessPeriodId;
        SendType = values.SendType;
        ImpactScopeId = values.ImpactScopeId;
        DominoEffectId = values.DominoEffectId;
        Modified(creator);
    }

    public int? VentureId { get; set; }
    public string? CreationDate { get; set; }
    public int? VentureProbabilityId { get; set; }
    public int? IntensityId { get; set; }
    public int? CompatibilityId { get; set; }
    public int? ComplexityId { get; set; }
    public int? UrgencyId { get; set; }
    public int? DurationId { get; set; }
    public int? ImpactId { get; set; }
    public int? VenturePeriodId { get; set; }
    public int? ProcessStepId { get; set; }
    public int? ProcessPeriodId { get; set; }
    public short? SendType { get; set; }
    public int? ImpactScopeId { get; set; }
    public int? DominoEffectId { get; set; }
    public Guid PositionGuid { get; set; }
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
    public Venture? Venture { get; set; }
    public VentureProbability? VentureProbability { get; set; }
    public Intensity? Intensity { get; set; }
    public Compatibility? Compatibility { get; set; }
    public Complexity? Complexity { get; set; }
    public Urgency? Urgency { get; set; }
    public Duration? Duration { get; set; }
    public Impact? Impact { get; set; }
    public VenturePeriod? VenturePeriod { get; set; }
    public ProcessStep? ProcessStep { get; set; }
    public ProcessPeriod? ProcessPeriod { get; set; }
    public ImpactScope? ImpactScope { get; set; }
    public DominoEffect? DominoEffect { get; set; }
}
