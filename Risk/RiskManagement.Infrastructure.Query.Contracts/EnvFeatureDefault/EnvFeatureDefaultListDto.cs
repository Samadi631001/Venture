namespace RiskManagement.Infrastructure.Query.Contracts.EnvFeatureDefault;
public record EnvFeatureDefaultListDto(int Id, Guid Guid, long Revision, double? Value, string? StartDate, string? EndDate, string? Series);
