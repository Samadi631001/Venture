using RiskManagement.Domain.ConsequenceAgg;
using RiskManagement.Domain.ProbabilityAgg;
using RiskManagement.Domain.ProcessPeriodAgg;
using RiskManagement.Domain.ProcessStepAgg;
using RiskManagement.Domain.RiskAnalysisAgg;
using RiskManagement.Domain.RiskRecordAgg;
using Epc.Domain;

namespace RiskManagement.Domain.RiskAnalysisLogAgg;

public class RiskAnalysisLog : AuditableAggregateRootBase<int>, IAggregateRoot, IPositionRecord
{
    public RiskAnalysisLog() { }

    public RiskAnalysisLog(Guid creator, Guid positionGuid) : base(creator)
    {
        PositionGuid = positionGuid;
    }

    public string? Date { get; set; }
    public int? RiskAnalysisId { get; set; }
    public int? RiskRecordId { get; set; }
    public string? PreviousAnalysisDate { get; set; }
    public int? ConsequenceBeforeId { get; set; }
    public int? ProbabilityBeforeId { get; set; }
    public string? PreviousApproachIds { get; set; }
    public int? ProcessStepId { get; set; }
    public int? ProcessPeriodId { get; set; }
    public string? NewAnalysisDate { get; set; }
    public int? ConsequenceAfterId { get; set; }
    public string? NewApproachIds { get; set; }
    public Guid PositionGuid { get; set; }
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
    public RiskAnalysis? RiskAnalysis { get; set; }
    public RiskRecord? RiskRecord { get; set; }
    public Consequence? ConsequenceBefore { get; set; }
    public Probability? ProbabilityBefore { get; set; }
    public ProcessStep? ProcessStep { get; set; }
    public ProcessPeriod? ProcessPeriod { get; set; }
    public Consequence? ConsequenceAfter { get; set; }
}
