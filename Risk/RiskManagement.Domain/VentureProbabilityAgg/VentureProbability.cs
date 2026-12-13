namespace RiskManagement.Domain.VentureProbabilityAgg;

public sealed class VentureProbability : IPositionRecord
{
    public int Id { get; set; }
    public string? ProbabilityDesc { get; set; }
    public int? ProbabilityNo { get; set; }
    public int? VentureColumnNameId { get; set; }
    public short? VentureType { get; set; }
    public Guid PositionGuid { get; set; }
    public Guid Guid { get; set; } = Guid.NewGuid();
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
}
