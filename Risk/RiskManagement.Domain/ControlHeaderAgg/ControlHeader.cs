using RiskManagement.Domain.ControlDetailAgg;
using RiskManagement.Domain.ProcessPeriodAgg;
using RiskManagement.Domain.ProcessStepAgg;
using RiskManagement.Domain.RiskDetailAgg;
using RiskManagement.Domain.RiskHeaderAgg;
using Epc.Domain;

namespace RiskManagement.Domain.ControlHeaderAgg;

public class ControlHeader : AuditableAggregateRootBase<int>, IAggregateRoot, IPositionRecord
{
    public ControlHeader() { }

    public ControlHeader(Guid creator, Guid positionGuid) : base(creator)
    {
        PositionGuid = positionGuid;
    }

    public void Edit(Guid creator, ControlHeader values)
    {
        Date = values.Date;
        ProjectId = values.ProjectId;
        ProcessStepId = values.ProcessStepId;
        ProcessPeriodId = values.ProcessPeriodId;
        Number = values.Number;
        RiskDetailId = values.RiskDetailId;
        RiskHeaderId = values.RiskHeaderId;
        Modified(creator);
    }

    public string? Date { get; set; }
    public int? ProjectId { get; set; }
    public int? ProcessStepId { get; set; }
    public int? ProcessPeriodId { get; set; }
    public int? Number { get; set; }
    public int? RiskDetailId { get; set; }
    public int? RiskHeaderId { get; set; }
    public Guid PositionGuid { get; set; }
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
    public List<ControlDetail> ControlDetails { get; set; } = [];
    public ProcessStep? ProcessStep { get; set; }
    public ProcessPeriod? ProcessPeriod { get; set; }
    public RiskDetail? RiskDetail { get; set; }
    public RiskHeader? RiskHeader { get; set; }
}
