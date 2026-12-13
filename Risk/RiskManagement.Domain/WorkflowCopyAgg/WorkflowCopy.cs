namespace RiskManagement.Domain.WorkflowCopyAgg;

public sealed class WorkflowCopy : IArchiveRecord
{
    public int Id { get; set; }
    public int WorkFlowPkey { get; set; }
    public int? TblFormsFkey { get; set; }
    public int? TblMasterFkey { get; set; }
    public int? TblDetailFkey { get; set; }
    public int? FlwProcessBoxFkey { get; set; }
    public int? PersoneliGetId { get; set; }
    public int? PersoneliGiveId { get; set; }
    public string? WorkFlowDate { get; set; }
    public string? WorkFlowTime { get; set; }
    public string? Comment { get; set; }
    public bool? WorkFlowIsRead { get; set; }
    public short? WorkFlowTypeSend { get; set; }
    public string? WorkFlowGetDate { get; set; }
    public string? WorkFlowGetTime { get; set; }
}
