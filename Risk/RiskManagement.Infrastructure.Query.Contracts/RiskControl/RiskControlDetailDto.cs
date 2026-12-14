namespace RiskManagement.Infrastructure.Query.Contracts.RiskControl;

public class RiskControlDetailDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    public short? ProcessType { get; set; }
    public string? Comment { get; set; }
    public int? MasterId { get; set; }
    public int? RiskAnalysisId { get; set; }
    public int? RiskRecordId { get; set; }
}
