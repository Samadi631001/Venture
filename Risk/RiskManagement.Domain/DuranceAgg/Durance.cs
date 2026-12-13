namespace RiskManagement.Domain.DuranceAgg;

public sealed class Durance : IPositionRecord
{
    public int Id { get; set; }
    public string? DuranceDesc { get; set; }
    public int? DuranceNo { get; set; }
    public short? VentureType { get; set; }
    public Guid PositionGuid { get; set; }
    public Guid Guid { get; set; } = Guid.NewGuid();
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
}
