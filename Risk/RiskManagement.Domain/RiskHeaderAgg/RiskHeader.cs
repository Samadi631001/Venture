namespace RiskManagement.Domain.RiskHeaderAgg;

public sealed class RiskHeader : IPositionRecord
{
    public int Id { get; set; }
    public int? PersoneliFkey { get; set; }
    public string? Date { get; set; }
    public int? No { get; set; }
    public int? TblOfficeFkey { get; set; }
    public int? FlwProcessBoxFkey { get; set; }
    public int? ProcessDorehHdrFkey { get; set; }
    public int? RiskFormsFkey { get; set; }
    public int? FormHdrOuterFkey { get; set; }
    public Guid PositionGuid { get; set; }
    public Guid Guid { get; set; } = Guid.NewGuid();
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
    public Guid? UnitGuid { get; set; }
}
