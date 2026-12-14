namespace RiskManagement.Infrastructure.Query.Contracts.IdentityComManage;
public record IdentityComManageListDto(int Id, Guid Guid, long Revision, string? Desc, int? IdentityHdrFkey);
