namespace RiskManagement.Domain.JobHazardsHeaderAgg;

public sealed class JobHazardsHeader : IPositionRecord
{
    public int Id { get; set; }
    public int? Creator { get; set; }
    public string? CreationDate { get; set; }
    public string? Title { get; set; }
    public int? HazarsTypeId { get; set; }
    public int? OfficeId { get; set; }
    public int? FormNumber { get; set; }
    public string? FormDate { get; set; }
    public int? ProcessDorehHdrId { get; set; }
    public int? FlwProcBoxId { get; set; }
    public short? NormalType { get; set; }
    public short? TypeSend { get; set; }
    public int? JobHazardsPeriodId { get; set; }
    public Guid PositionGuid { get; set; }
    public Guid Guid { get; set; } = Guid.NewGuid();
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
    public Guid? UnitGuid { get; set; }
}
