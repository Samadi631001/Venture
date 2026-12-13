namespace RiskManagement.Domain.ComplexityAgg;

public sealed class Complexity : IPositionRecord
{
    public int Id { get; set; }
    public string? ComplexityDesc { get; set; }
    public int? ComplexityNo { get; set; }
    public Guid PositionGuid { get; set; }
    public Guid Guid { get; set; } = Guid.NewGuid();
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
}
