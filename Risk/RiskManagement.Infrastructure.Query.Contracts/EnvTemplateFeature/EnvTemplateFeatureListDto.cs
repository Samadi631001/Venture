namespace RiskManagement.Infrastructure.Query.Contracts.EnvTemplateFeature;
public record EnvTemplateFeatureListDto(int Id, Guid Guid, long Revision, int? TableFkey, int? EnvTemplateActivityFkey, byte? PType);
