namespace RiskManagement.Domain.IdentityHeaderAgg;

public sealed class IdentityHeader : IPositionRecord
{
    public int Id { get; set; }
    public int? RiskDtlFkey { get; set; }
    public int? RiskHdrFkey { get; set; }
    public short? LocationType { get; set; }
    public string? Comment { get; set; }
    public string? TimeRisk { get; set; }
    public string? Identity { get; set; }
    public string? Date { get; set; }
    public string? RiskTypeInsideListFkey { get; set; }
    public string? RiskTypeInsideListRoykardFkey { get; set; }
    public int? RiskTypeInsideFkey { get; set; }
    public Guid PositionGuid { get; set; }
    public Guid Guid { get; set; } = Guid.NewGuid();
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
    public Guid? CreatedByUserGuid { get; set; }
}
