namespace RiskManagement.Infrastructure.Query.Contracts.EnvTemplateActivity;
public record EnvTemplateActivityDetailDto(int Id, Guid Guid, long Revision, int? EnvActivityFkey, int? EnvTemplateOfficeFkey, Guid? UnitGuid);
