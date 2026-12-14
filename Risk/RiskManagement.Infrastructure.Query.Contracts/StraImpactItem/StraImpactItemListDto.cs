namespace RiskManagement.Infrastructure.Query.Contracts.StraImpactItem;
public record StraImpactItemListDto(int Id, Guid Guid, long Revision, string? Title, int? Score);
