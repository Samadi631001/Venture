namespace RiskManagement.Infrastructure.Query.Contracts.RiskType;
public record RiskTypeDetailDto(Guid Guid, long Revision, string Title, Guid UnitGuid, int IsActive, DateTime Created);
