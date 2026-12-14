namespace RiskManagement.Infrastructure.Query.Contracts.FormDefinition;

public class FormDefinitionComboDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public string Title { get; set; } = null!;
}
