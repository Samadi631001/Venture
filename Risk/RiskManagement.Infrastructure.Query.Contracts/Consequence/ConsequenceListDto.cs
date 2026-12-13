namespace RiskManagement.Infrastructure.Query.Contracts.Consequence;
public record ConsequenceListDto(Guid Guid, long Revision, string Title, int Number, string? LatinDesc, string? Comment, int IsActive, DateTime Created);
