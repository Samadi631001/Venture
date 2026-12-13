namespace RiskManagement.Domain.ChemicalAgg;

public sealed class Chemical : IPositionRecord
{
    public int Id { get; set; }
    public string? PershianDesc { get; set; }
    public string? DisplayDoc { get; set; }
    public Guid PositionGuid { get; set; }
    public Guid Guid { get; set; } = Guid.NewGuid();
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
}
