namespace RiskManagement.Infrastructure.Query.Contracts.EnvTemplateActivity;
public record EnvTemplateActivityListDto(int Id, Guid Guid, long Revision, int? EnvActivityFkey, int? EnvTemplateOfficeFkey, Guid? UnitGuid);
