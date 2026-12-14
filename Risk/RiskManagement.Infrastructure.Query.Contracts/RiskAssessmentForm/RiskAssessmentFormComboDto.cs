namespace RiskManagement.Infrastructure.Query.Contracts.RiskAssessmentForm;

public class RiskAssessmentFormComboDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public string Title { get; set; } = null!;
}
