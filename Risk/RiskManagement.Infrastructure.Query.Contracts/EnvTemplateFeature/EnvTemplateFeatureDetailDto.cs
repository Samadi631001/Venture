namespace RiskManagement.Infrastructure.Query.Contracts.EnvTemplateFeature;
public record EnvTemplateFeatureDetailDto(int Id, Guid Guid, long Revision, int? TableFkey, int? EnvTemplateActivityFkey, byte? PType);
