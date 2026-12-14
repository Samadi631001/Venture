namespace RiskManagement.Infrastructure.Query.Contracts.Workflow;

public class WorkflowComboDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public string Title { get; set; } = null!;
}
