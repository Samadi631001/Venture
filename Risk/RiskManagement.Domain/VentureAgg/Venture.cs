namespace RiskManagement.Domain.VentureAgg;

public sealed class Venture : IPositionRecord
{
    public int Id { get; set; }
    public int? PersoneliFkey { get; set; }
    public int? UserGroupFkey { get; set; }
    public int? RiskTypeInsideFkey { get; set; }
    public int? OfficeFkey { get; set; }
    public string? FormNumber { get; set; }
    public short? Vtype { get; set; }
    public string? Descript { get; set; }
    public int? VentureIdentity { get; set; }
    public string? CreationDate { get; set; }
    public string? DateWrite { get; set; }
    public int? FlwProcessBoxFkey { get; set; }
    public int? ProcessDorehHdrFkey { get; set; }
    public int? ImpactFkey { get; set; }
    public short? TypeSend { get; set; }
    public int? PeriodFkey { get; set; }
    public int? VentureResponseFkey { get; set; }
    public int? TopReport { get; set; }
    public string? ManageChangeNo { get; set; }
    public Guid PositionGuid { get; set; }
    public Guid Guid { get; set; } = Guid.NewGuid();
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
    public Guid? UnitGuid { get; set; }
}
