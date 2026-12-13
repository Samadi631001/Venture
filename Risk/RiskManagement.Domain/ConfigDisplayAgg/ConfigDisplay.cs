namespace RiskManagement.Domain.ConfigDisplayAgg;

public sealed class ConfigDisplay : IPositionRecord
{
    public int Id { get; set; }
    public int? UserFkey { get; set; }
    public string? ImagePath { get; set; }
    public short? StyleIndex { get; set; }
    public int? SystemId { get; set; }
    public Guid PositionGuid { get; set; }
    public Guid Guid { get; set; } = Guid.NewGuid();
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
}
