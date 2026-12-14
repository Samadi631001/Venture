namespace RiskManagement.Infrastructure.Query.Contracts.RiskMain;
public record RiskMainDetailDto(int Id, Guid Guid, long Revision, int? RiskFormsFkey, string? Date, short? PType, string? GroupDesc, string? Desc, string? Payamad1, string? Payamad2, string? Payamad3, string? Comment, short? TimeRisk, short? LocationType, short? Identity, int? RiskTypeInsideFkey, int? RiskTypeFkey, Guid? UnitGuid);
