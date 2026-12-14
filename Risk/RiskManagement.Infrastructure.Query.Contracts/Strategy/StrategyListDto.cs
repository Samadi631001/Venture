namespace RiskManagement.Infrastructure.Query.Contracts.Strategy;
public record StrategyListDto(int Id, Guid Guid, long Revision, string? LatinName, string? Title, int? QSPMScore);
