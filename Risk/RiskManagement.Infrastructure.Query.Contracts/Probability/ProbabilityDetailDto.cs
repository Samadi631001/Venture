namespace RiskManagement.Infrastructure.Query.Contracts.Probability;
public record ProbabilityDetailDto(Guid Guid, long Revision, string Title, string Abbreviation, string? LatinDesc, string? Comment, int IsActive, DateTime Created);
