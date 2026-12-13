namespace RiskManagement.Domain.CompatibilityAgg;

public sealed class Compatibility : IPositionRecord
{
    public int Id { get; set; }
    public string? CompatibilityDesc { get; set; }
    public int? CompatibilityNo { get; set; }
    public int? VentureColumnNameId { get; set; }
    public short? VentureType { get; set; }
    public Guid PositionGuid { get; set; }
    public Guid Guid { get; set; } = Guid.NewGuid();
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
}
