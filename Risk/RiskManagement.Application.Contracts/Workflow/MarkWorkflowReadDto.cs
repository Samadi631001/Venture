using Epc.Application.Command;
namespace RiskManagement.Application.Contracts.Workflow;

public class MarkWorkflowReadDto : ICommand
{
    public Guid Guid { get; set; }
    public long Revision { get; set; }
}
