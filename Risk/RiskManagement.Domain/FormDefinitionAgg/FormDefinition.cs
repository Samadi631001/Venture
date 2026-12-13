namespace RiskManagement.Domain.FormDefinitionAgg;

public sealed class FormDefinition : IPositionRecord
{
    public int Id { get; set; }
    public string? Desc { get; set; }
    public Guid PositionGuid { get; set; }
    public Guid Guid { get; set; } = Guid.NewGuid();
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
}
