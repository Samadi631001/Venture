namespace RiskManagement.Infrastructure.Query.Contracts.RiskTypeInside;
public record RiskTypeInsideDetailDto(int Id, Guid Guid, long Revision, string? Desc, short? Type, string? RiskGroupName, string? Comment1, string? Comment2);
