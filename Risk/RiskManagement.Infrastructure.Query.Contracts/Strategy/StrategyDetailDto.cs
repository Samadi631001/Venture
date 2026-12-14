namespace RiskManagement.Infrastructure.Query.Contracts.Strategy;
public record StrategyDetailDto(int Id, Guid Guid, long Revision, string? LatinName, string? Title, int? QSPMScore);
