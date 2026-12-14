namespace RiskManagement.Infrastructure.Query.Contracts.Approach;
public record ApproachListDto(int Id, Guid Guid, long Revision, string? Desc, short? PType);
