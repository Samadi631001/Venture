namespace RiskManagement.Infrastructure.Query.Contracts.RiskAssessmentForm;

public class RiskAssessmentFormDetailDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    public string? Name { get; set; }
}
