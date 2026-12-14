namespace RiskManagement.Infrastructure.Query.Contracts.Workflow;
public record WorkflowDetailDto(int Id, Guid Guid, long Revision, int? TblFormsFkey, int? TblMasterFkey, int? TblDetailFkey, int? FlwProcessBoxFkey, string? Date, string? Time, string? Comment, bool? IsRead, short? TypeSend, string? GetDate, string? GetTime, Guid SenderPositionGuid, Guid ReceiverPositionGuid);
