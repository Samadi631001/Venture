namespace RiskManagement.Infrastructure.Query.Contracts.RiskAnalysis;

public class RiskAnalysisComboDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public string Title { get; set; } = null!;
}
