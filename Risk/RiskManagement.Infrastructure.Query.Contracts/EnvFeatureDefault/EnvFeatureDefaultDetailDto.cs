namespace RiskManagement.Infrastructure.Query.Contracts.EnvFeatureDefault;
public record EnvFeatureDefaultDetailDto(int Id, Guid Guid, long Revision, double? Value, string? StartDate, string? EndDate, string? Series);
