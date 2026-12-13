namespace RiskManagement.Domain.IntensityAgg;

public sealed class Intensity : IPositionRecord
{
    public int Id { get; set; }
    public int? IntensityFactor { get; set; }
    public string? IntensityTitle { get; set; }
    public string? IntensityRange { get; set; }
    public int? VentureColumnNameId { get; set; }
    public short? VentureType { get; set; }
    public Guid PositionGuid { get; set; }
    public Guid Guid { get; set; } = Guid.NewGuid();
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
}
