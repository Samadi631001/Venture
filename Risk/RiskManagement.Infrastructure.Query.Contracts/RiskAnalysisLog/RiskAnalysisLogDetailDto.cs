namespace RiskManagement.Infrastructure.Query.Contracts.RiskAnalysisLog;

public class RiskAnalysisLogDetailDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public long Revision { get; set; }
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
}
