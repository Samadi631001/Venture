namespace RiskManagement.Infrastructure.Query.Contracts.Probability;
public record ProbabilityListDto(Guid Guid, long Revision, string Title, string Abbreviation, string? LatinDesc, string? Comment, int IsActive, DateTime Created);
