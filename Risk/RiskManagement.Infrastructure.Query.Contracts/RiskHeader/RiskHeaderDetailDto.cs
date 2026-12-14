namespace RiskManagement.Infrastructure.Query.Contracts.RiskHeader;
public record RiskHeaderDetailDto(int Id, Guid Guid, long Revision, string? Date, int? No, int? FlwProcessBoxFkey, int? ProcessDorehHdrFkey, int? RiskFormsFkey, int? FormHdrOuterFkey, Guid? UnitGuid);
