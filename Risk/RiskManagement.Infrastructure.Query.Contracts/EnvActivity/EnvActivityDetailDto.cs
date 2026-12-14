namespace RiskManagement.Infrastructure.Query.Contracts.EnvActivity;
public record EnvActivityDetailDto(int Id, Guid Guid, long Revision, string? Desc, bool? Exception, short? Ptype);
