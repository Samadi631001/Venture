namespace RiskManagement.Infrastructure.Query.Contracts.StrategyImpactItem;

public class StrategyImpactItemDetailDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    public string? Title { get; set; }
    public int? Score { get; set; }
}
