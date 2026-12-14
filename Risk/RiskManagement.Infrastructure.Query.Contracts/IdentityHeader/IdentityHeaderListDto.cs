namespace RiskManagement.Infrastructure.Query.Contracts.IdentityHeader;
public record IdentityHeaderListDto(int Id, Guid Guid, long Revision, int? RiskDtlFkey, int? RiskHdrFkey, short? LocationType, string? Comment, string? TimeRisk, string? Identity, string? Date, string? RiskTypeInsideListFkey, string? RiskTypeInsideListRoykardFkey, int? RiskTypeInsideFkey);
