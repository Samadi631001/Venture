namespace RiskManagement.Infrastructure.Query.Contracts.FormDefinition;

public class FormDefinitionListDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    public string? Description { get; set; }
}
