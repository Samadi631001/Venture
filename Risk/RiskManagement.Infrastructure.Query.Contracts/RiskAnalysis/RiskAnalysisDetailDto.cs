namespace RiskManagement.Infrastructure.Query.Contracts.RiskAnalysis;

public class RiskAnalysisDetailDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    public string? Date { get; set; }
    public string? Number { get; set; }
    public int? RiskRecordId { get; set; }
    public int? ConsequenceId { get; set; }
    public int? ProbabilityId { get; set; }
    public string? ApproachIds { get; set; }
    public int? ProcessStepId { get; set; }
    public int? ProcessPeriodId { get; set; }
}
