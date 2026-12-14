namespace RiskManagement.Infrastructure.Query.Contracts.StrategyImpactItem;

public class StrategyImpactItemComboDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public string Title { get; set; } = null!;
}
