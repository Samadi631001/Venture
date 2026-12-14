namespace RiskManagement.Infrastructure.Query.Contracts.RiskHeader;

public class RiskHeaderDetailDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    public string? Date { get; set; }
    public int? Number { get; set; }
    public int? ProcessStepId { get; set; }
    public int? ProcessPeriodId { get; set; }
    public int? RiskAssessmentFormId { get; set; }
    public int? ExternalFormHeaderId { get; set; }
    public Guid? UnitGuid { get; set; }
}
