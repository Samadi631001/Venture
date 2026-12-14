using Epc.Application.Command;
namespace RiskManagement.Application.Contracts.Workflow;

public record ProcessWorkflowDto(string Kind, Guid Guid, int Sequence, long Revision,
    string Action, Guid? Receiver, string? Comment, int? PeriodId) : ICommand;
