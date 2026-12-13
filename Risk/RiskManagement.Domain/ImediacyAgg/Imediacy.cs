namespace RiskManagement.Domain.ImediacyAgg;

public sealed class Imediacy : IPositionRecord
{
    public int Id { get; set; }
    public string? ImediacyDesc { get; set; }
    public int? ImediacyNo { get; set; }
    public short? VentureType { get; set; }
    public Guid PositionGuid { get; set; }
    public Guid Guid { get; set; } = Guid.NewGuid();
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
}
