namespace RiskManagement.Infrastructure.Query.Contracts.EnvFeature;
public record EnvFeatureListDto(int Id, Guid Guid, long Revision, string? Desc, short PType);
