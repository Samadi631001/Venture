using Epc.Application.Command;
namespace RiskManagement.Application.Contracts.Workflow;
public record MarkWorkflowReadDto(Guid Guid, long Revision) : ICommand;
