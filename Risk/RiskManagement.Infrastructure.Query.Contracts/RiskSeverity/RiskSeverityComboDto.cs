namespace RiskManagement.Infrastructure.Query.Contracts.RiskSeverity;

public class RiskSeverityComboDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public string Title { get; set; } = null!;
}
