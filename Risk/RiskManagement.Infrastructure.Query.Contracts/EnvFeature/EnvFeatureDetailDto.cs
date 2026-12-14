namespace RiskManagement.Infrastructure.Query.Contracts.EnvFeature;
public record EnvFeatureDetailDto(int Id, Guid Guid, long Revision, string? Desc, short PType);
