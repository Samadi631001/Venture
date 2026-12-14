namespace RiskManagement.Infrastructure.Query.Contracts.IdentityComManage;
public record IdentityComManageDetailDto(int Id, Guid Guid, long Revision, string? Desc, int? IdentityHdrFkey);
