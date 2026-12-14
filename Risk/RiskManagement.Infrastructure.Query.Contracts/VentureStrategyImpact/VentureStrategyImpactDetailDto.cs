namespace RiskManagement.Infrastructure.Query.Contracts.VentureStrategyImpact;

public class VentureStrategyImpactDetailDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    public int? VentureId { get; set; }
    public int? RiskStrategyId { get; set; }
    public int? StrategyImpactItemId { get; set; }
}
