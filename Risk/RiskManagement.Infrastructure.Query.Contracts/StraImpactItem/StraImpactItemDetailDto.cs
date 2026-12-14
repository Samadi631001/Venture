namespace RiskManagement.Infrastructure.Query.Contracts.StraImpactItem;
public record StraImpactItemDetailDto(int Id, Guid Guid, long Revision, string? Title, int? Score);
