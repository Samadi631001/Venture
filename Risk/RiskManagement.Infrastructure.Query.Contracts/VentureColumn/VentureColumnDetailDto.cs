namespace RiskManagement.Infrastructure.Query.Contracts.VentureColumn;

public class VentureColumnDetailDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    public string? Title { get; set; }
    public int? FormDefinitionId { get; set; }
}
