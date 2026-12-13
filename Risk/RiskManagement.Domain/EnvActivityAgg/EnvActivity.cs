namespace RiskManagement.Domain.EnvActivityAgg;

public sealed class EnvActivity : IPositionRecord
{
    public int Id { get; set; }
    public string? Desc { get; set; }
    public bool? Exception { get; set; }
    public short? Ptype { get; set; }
    public Guid PositionGuid { get; set; }
    public Guid Guid { get; set; } = Guid.NewGuid();
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
}
