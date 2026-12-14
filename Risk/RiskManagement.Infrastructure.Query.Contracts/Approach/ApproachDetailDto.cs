namespace RiskManagement.Infrastructure.Query.Contracts.Approach;
public record ApproachDetailDto(int Id, Guid Guid, long Revision, string? Desc, short? PType);
