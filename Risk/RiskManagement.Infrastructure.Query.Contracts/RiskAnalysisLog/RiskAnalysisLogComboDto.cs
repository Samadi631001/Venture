namespace RiskManagement.Infrastructure.Query.Contracts.RiskAnalysisLog;

public class RiskAnalysisLogComboDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public string Title { get; set; } = null!;
}
