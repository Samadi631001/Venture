namespace RiskManagement.Infrastructure.Query.Contracts.ForceRisk;
public record ForceRiskListDto(int Id, Guid Guid, long Revision, string? Desc, string? Abbreviation, int? ApproachFkey, bool? IsFormIdentity);
