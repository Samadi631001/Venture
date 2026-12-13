namespace RiskManagement.Domain.HdrStructureAgg;

public sealed class HdrStructure : IPositionRecord
{
    public int Id { get; set; }
    public string? Desc { get; set; }
    public string? Seprator { get; set; }
    public short? FileType { get; set; }
    public Guid PositionGuid { get; set; }
    public Guid Guid { get; set; } = Guid.NewGuid();
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
}
