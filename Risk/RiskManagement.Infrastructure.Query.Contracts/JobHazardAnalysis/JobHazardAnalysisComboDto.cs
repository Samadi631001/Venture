namespace RiskManagement.Infrastructure.Query.Contracts.JobHazardAnalysis;

public class JobHazardAnalysisComboDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public string Title { get; set; } = null!;
}
