namespace RiskManagement.Domain.EnvTemplateFeatureAgg;

public sealed class EnvTemplateFeature : IPositionRecord
{
    public int Id { get; set; }
    public int? TableFkey { get; set; }
    public int? EnvTemplateActivityFkey { get; set; }
    public byte? PType { get; set; }
    public Guid PositionGuid { get; set; }
    public Guid Guid { get; set; } = Guid.NewGuid();
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
}
