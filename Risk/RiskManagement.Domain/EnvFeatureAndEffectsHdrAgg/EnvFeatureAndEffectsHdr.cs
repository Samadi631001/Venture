namespace RiskManagement.Domain.EnvFeatureAndEffectsHdrAgg;

public sealed class EnvFeatureAndEffectsHdr : IPositionRecord
{
    public int Id { get; set; }
    public string? Date { get; set; }
    public int? Year { get; set; }
    public int? UserFkey { get; set; }
    public int? ProcessLevelFkey { get; set; }
    public int? OfficeFkey { get; set; }
    public short Ptype { get; set; }
    public short? TypeSend { get; set; }
    public string? FormNumber { get; set; }
    public Guid PositionGuid { get; set; }
    public Guid Guid { get; set; } = Guid.NewGuid();
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
    public Guid? UnitGuid { get; set; }
}
