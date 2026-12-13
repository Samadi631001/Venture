namespace RiskManagement.Infrastructure.Query.Contracts.RiskType;
public record RiskTypeListDto(Guid Guid, long Revision, string Title, Guid UnitGuid, int IsActive, DateTime Created);
