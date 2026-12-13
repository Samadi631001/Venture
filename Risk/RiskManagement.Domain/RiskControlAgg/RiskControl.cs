namespace RiskManagement.Domain.RiskControlAgg;

public sealed class RiskControl : IPositionRecord
{
    public int Id { get; set; }
    public short? PType { get; set; }
    public string? Comment { get; set; }
    public int? TblMasterFkey { get; set; }
    public int? RiskAnalizeFkey { get; set; }
    public int? RiskMainFkey { get; set; }
    public Guid PositionGuid { get; set; }
    public Guid Guid { get; set; } = Guid.NewGuid();
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
}
