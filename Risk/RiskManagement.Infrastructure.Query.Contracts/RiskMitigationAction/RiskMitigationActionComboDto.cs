namespace RiskManagement.Infrastructure.Query.Contracts.RiskMitigationAction;

public class RiskMitigationActionComboDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public string Title { get; set; } = null!;
}
