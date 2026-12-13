namespace RiskManagement.Domain.DtlStructureAgg;

public sealed class DtlStructure : IPositionRecord
{
    public int Id { get; set; }
    public int? HdrStructureFkey { get; set; }
    public int? Radif { get; set; }
    public string? LName { get; set; }
    public string? FName { get; set; }
    public short? FldType { get; set; }
    public int? ColNo { get; set; }
    public int? CharCount { get; set; }
    public int? StartIndex { get; set; }
    public Guid PositionGuid { get; set; }
    public Guid Guid { get; set; } = Guid.NewGuid();
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
}
