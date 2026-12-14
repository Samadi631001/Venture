namespace RiskManagement.Infrastructure.Query.Contracts.RiskAssessmentForm;

public class RiskAssessmentFormListDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    public string? Name { get; set; }
}
