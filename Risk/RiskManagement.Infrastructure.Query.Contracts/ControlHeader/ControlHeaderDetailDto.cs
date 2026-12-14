namespace RiskManagement.Infrastructure.Query.Contracts.ControlHeader;
public record ControlHeaderDetailDto(int Id, Guid Guid, long Revision, string? Date, int? ProjectFkey, int? FlwProcessBoxFkey, int? ProcessDorehHdrFkey, int? Number, int? RiskDtlFkey, int? RiskHdrFkey);
