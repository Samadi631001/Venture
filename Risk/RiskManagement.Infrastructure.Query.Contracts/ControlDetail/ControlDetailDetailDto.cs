namespace RiskManagement.Infrastructure.Query.Contracts.ControlDetail;
public record ControlDetailDetailDto(int Id, Guid Guid, long Revision, int? ControlHdrFkey, string? StartDate, string? EndDate, int? ProjectDtlFkey, string? Desc, string? Manabe, Guid? ExecutorPositionGuid);
