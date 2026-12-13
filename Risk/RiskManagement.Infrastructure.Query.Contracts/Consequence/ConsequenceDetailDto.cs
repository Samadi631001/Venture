namespace RiskManagement.Infrastructure.Query.Contracts.Consequence;
public record ConsequenceDetailDto(Guid Guid, long Revision, string Title, int Number, string? LatinDesc, string? Comment, int IsActive, DateTime Created);
