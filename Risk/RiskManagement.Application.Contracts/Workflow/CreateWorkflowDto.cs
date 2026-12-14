using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.Workflow;

public class CreateWorkflowDto : ICommand
{
    public int? FormDefinitionId { get; set; }
    public int? MasterId { get; set; }
    public int? DetailId { get; set; }
    public int? ProcessStepId { get; set; }
    [MaxLength(500)]
    public string? Comment { get; set; }
    public short? SendType { get; set; }
    [Required]
    public Guid ReceiverPositionGuid { get; set; }
}
