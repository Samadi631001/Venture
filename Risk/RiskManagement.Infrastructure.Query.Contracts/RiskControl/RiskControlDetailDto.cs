namespace RiskManagement.Infrastructure.Query.Contracts.RiskControl;
public record RiskControlDetailDto(int Id, Guid Guid, long Revision, short? PType, string? Comment, int? TblMasterFkey, int? RiskAnalizeFkey, int? RiskMainFkey);
