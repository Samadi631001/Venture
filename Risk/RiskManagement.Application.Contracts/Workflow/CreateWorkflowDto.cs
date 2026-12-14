using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.Workflow;
public record CreateWorkflowDto(
    int? TblFormsFkey,
    int? TblMasterFkey,
    int? TblDetailFkey,
    int? FlwProcessBoxFkey,
    [MaxLength(500)] string? Comment,
    short? TypeSend,
    [Required] Guid ReceiverPositionGuid) : ICommand;
