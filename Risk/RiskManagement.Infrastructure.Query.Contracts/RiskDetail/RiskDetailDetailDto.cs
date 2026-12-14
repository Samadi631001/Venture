namespace RiskManagement.Infrastructure.Query.Contracts.RiskDetail;
public record RiskDetailDetailDto(int Id, Guid Guid, long Revision, int? RiskHdrFkey, string? Desc, int? RiskTypeFkey, int? ConsequenceFkey, int? ProbabilityFkey, int? FormOuterFkey, short? AmelType, string? ApproachListFkey);
