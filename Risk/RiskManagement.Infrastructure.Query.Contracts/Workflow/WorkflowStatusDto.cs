using RiskManagement.Domain.WorkflowAgg;
namespace RiskManagement.Infrastructure.Query.Contracts.Workflow;

public record WorkflowStatusQuery(string Kind, Guid Guid);
public record WorkflowStatusDto(DocumentFlow Flow, FlowOption[] Options);
