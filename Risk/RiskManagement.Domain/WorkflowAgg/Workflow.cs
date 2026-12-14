using RiskManagement.Domain.FormDefinitionAgg;
using RiskManagement.Domain.ProcessStepAgg;
using Epc.Domain;

namespace RiskManagement.Domain.WorkflowAgg;

public class Workflow : AuditableAggregateRootBase<int>, IAggregateRoot, IPositionRecord
{
    public Workflow() { }

    public Workflow(Guid creator, Guid positionGuid) : base(creator)
    {
        PositionGuid = positionGuid;
    }

    public int? FormDefinitionId { get; set; }
    public Guid? DocumentGuid { get; set; }
    public string? DocumentKind { get; set; }
    public int? ProcessVersion { get; set; }
    public int? Sequence { get; set; }
    public int? Stage { get; set; }
    public string? Decision { get; set; }
    public int? TargetPeriodId { get; set; }
    public int? MasterId { get; set; }
    public int? DetailId { get; set; }
    public int? ProcessStepId { get; set; }
    public string? Date { get; set; }
    public string? Time { get; set; }
    public string? Comment { get; set; }
    public bool? IsRead { get; set; }
    public short? SendType { get; set; }
    public string? ReceivedDate { get; set; }
    public string? ReceivedTime { get; set; }
    public Guid PositionGuid { get; set; }
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
    public Guid SenderPositionGuid { get; set; }
    public Guid ReceiverPositionGuid { get; set; }
    public FormDefinition? FormDefinition { get; set; }
    public ProcessStep? ProcessStep { get; set; }
}
