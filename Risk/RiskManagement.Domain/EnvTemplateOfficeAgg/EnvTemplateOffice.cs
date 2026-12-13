namespace RiskManagement.Domain.EnvTemplateOfficeAgg;

public sealed class EnvTemplateOffice : IPositionRecord
{
    public int Id { get; set; }
    public int? OfficeFkey { get; set; }
    public short Ptype { get; set; }
    public Guid PositionGuid { get; set; }
    public Guid Guid { get; set; } = Guid.NewGuid();
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
    public Guid? UnitGuid { get; set; }
}
