namespace RiskManagement.Infrastructure.Query.Contracts.ControlHeader;

public class ControlHeaderListDto
{
    public int Stage { get; set; }
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    public string? Date { get; set; }
    public int? ProjectId { get; set; }
    public int? ProcessStepId { get; set; }
    public int? ProcessPeriodId { get; set; }
    public int? Number { get; set; }
    public int? RiskDetailId { get; set; }
    public int? RiskHeaderId { get; set; }
}
