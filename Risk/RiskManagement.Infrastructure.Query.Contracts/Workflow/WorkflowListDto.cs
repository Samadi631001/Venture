namespace RiskManagement.Infrastructure.Query.Contracts.Workflow;

public class WorkflowListDto
{
    public bool IsPending { get; set; }
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    public int? FormDefinitionId { get; set; }
    public Guid? DocumentGuid { get; set; }
    public string? DocumentKind { get; set; }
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
    public Guid SenderPositionGuid { get; set; }
    public Guid ReceiverPositionGuid { get; set; }
}
