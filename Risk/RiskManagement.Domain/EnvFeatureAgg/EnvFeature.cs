namespace RiskManagement.Domain.EnvFeatureAgg;

public sealed class EnvFeature : IPositionRecord
{
    public int Id { get; set; }
    public string? Desc { get; set; }
    public short PType { get; set; }
    public Guid PositionGuid { get; set; }
    public Guid Guid { get; set; } = Guid.NewGuid();
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
}
