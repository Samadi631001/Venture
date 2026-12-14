namespace RiskManagement.Infrastructure.Query.Contracts.IdentityHeader;
public record IdentityHeaderDetailDto(int Id, Guid Guid, long Revision, int? RiskDtlFkey, int? RiskHdrFkey, short? LocationType, string? Comment, string? TimeRisk, string? Identity, string? Date, string? RiskTypeInsideListFkey, string? RiskTypeInsideListRoykardFkey, int? RiskTypeInsideFkey);
