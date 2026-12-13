namespace RiskManagement.Domain.WorkflowAgg;

public sealed class Workflow : IPositionRecord
{
    public int Id { get; set; }
    public int? TblFormsFkey { get; set; }
    public int? TblMasterFkey { get; set; }
    public int? TblDetailFkey { get; set; }
    public int? FlwProcessBoxFkey { get; set; }
    public int? PersoneliGetId { get; set; }
    public int? PersoneliGiveId { get; set; }
    public string? Date { get; set; }
    public string? Time { get; set; }
    public string? Comment { get; set; }
    public bool? IsRead { get; set; }
    public short? TypeSend { get; set; }
    public string? GetDate { get; set; }
    public string? GetTime { get; set; }
    public Guid PositionGuid { get; set; }
    public Guid Guid { get; set; } = Guid.NewGuid();
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
    public Guid SenderPositionGuid { get; set; }
    public Guid ReceiverPositionGuid { get; set; }
}
