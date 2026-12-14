namespace RiskManagement.Infrastructure.Query.Contracts.EnvironmentalAssessment;

public class EnvironmentalAssessmentComboDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public string Title { get; set; } = null!;
}
