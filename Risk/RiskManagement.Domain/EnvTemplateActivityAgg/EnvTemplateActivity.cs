namespace RiskManagement.Domain.EnvTemplateActivityAgg;

public sealed class EnvTemplateActivity : IPositionRecord
{
    public int Id { get; set; }
    public int? EnvActivityFkey { get; set; }
    public int? EnvTemplateOfficeFkey { get; set; }
    public Guid PositionGuid { get; set; }
    public Guid Guid { get; set; } = Guid.NewGuid();
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
    public Guid? UnitGuid { get; set; }
}
