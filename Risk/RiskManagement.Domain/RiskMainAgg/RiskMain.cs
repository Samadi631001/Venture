namespace RiskManagement.Domain.RiskMainAgg;

public sealed class RiskMain : IPositionRecord
{
    public int Id { get; set; }
    public int? RiskFormsFkey { get; set; }
    public string? Date { get; set; }
    public int? PersoneliFkey { get; set; }
    public short? PType { get; set; }
    public string? GroupDesc { get; set; }
    public string? Desc { get; set; }
    public string? Payamad1 { get; set; }
    public string? Payamad2 { get; set; }
    public string? Payamad3 { get; set; }
    public string? Comment { get; set; }
    public short? TimeRisk { get; set; }
    public short? LocationType { get; set; }
    public short? Identity { get; set; }
    public int? RiskTypeInsideFkey { get; set; }
    public int? OfficeFkey { get; set; }
    public int? RiskTypeFkey { get; set; }
    public Guid PositionGuid { get; set; }
    public Guid Guid { get; set; } = Guid.NewGuid();
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
    public Guid? UnitGuid { get; set; }
}
