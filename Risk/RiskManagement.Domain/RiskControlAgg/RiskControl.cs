using RiskManagement.Domain.RiskAnalysisAgg;
using RiskManagement.Domain.RiskRecordAgg;
using Epc.Domain;

namespace RiskManagement.Domain.RiskControlAgg;

public class RiskControl : AuditableAggregateRootBase<int>, IAggregateRoot, IPositionRecord
{
    public RiskControl() { }

    public RiskControl(Guid creator, Guid positionGuid) : base(creator)
    {
        PositionGuid = positionGuid;
    }

    public void Edit(Guid creator, RiskControl values)
    {
        ProcessType = values.ProcessType;
        Comment = values.Comment;
        MasterId = values.MasterId;
        RiskAnalysisId = values.RiskAnalysisId;
        RiskRecordId = values.RiskRecordId;
        Modified(creator);
    }

    public short? ProcessType { get; set; }
    public string? Comment { get; set; }
    public int? MasterId { get; set; }
    public int? RiskAnalysisId { get; set; }
    public int? RiskRecordId { get; set; }
    public Guid PositionGuid { get; set; }
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
    public RiskAnalysis? RiskAnalysis { get; set; }
    public RiskRecord? RiskRecord { get; set; }
}
