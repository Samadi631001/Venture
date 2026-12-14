namespace RiskManagement.Infrastructure.Query.Contracts.EnvironmentalAssessmentDetail;

public class EnvironmentalAssessmentDetailComboDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public string Title { get; set; } = null!;
}
