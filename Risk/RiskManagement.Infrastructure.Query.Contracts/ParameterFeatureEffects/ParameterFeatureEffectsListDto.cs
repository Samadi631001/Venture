namespace RiskManagement.Infrastructure.Query.Contracts.ParameterFeatureEffects;
public record ParameterFeatureEffectsListDto(int Id, Guid Guid, long Revision, int? Parent, int? LevelNo, int? Code, bool? IsLastLevel, string? Title, double? Score, string? TotalCode, string? PollutantTitle, string? MeasuringUnit, string? AcceptableLimit);
