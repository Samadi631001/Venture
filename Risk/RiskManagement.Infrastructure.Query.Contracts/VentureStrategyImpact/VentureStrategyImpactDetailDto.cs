namespace RiskManagement.Infrastructure.Query.Contracts.VentureStrategyImpact;
public record VentureStrategyImpactDetailDto(int Id, Guid Guid, long Revision, int? VentureId, int? StrategyId, int? ImpactItemId);
