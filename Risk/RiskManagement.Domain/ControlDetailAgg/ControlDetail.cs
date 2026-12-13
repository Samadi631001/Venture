namespace RiskManagement.Domain.ControlDetailAgg;

public sealed class ControlDetail : IPositionRecord
{
    public int Id { get; set; }
    public int? ControlHdrFkey { get; set; }
    public string? StartDate { get; set; }
    public string? EndDate { get; set; }
    public int? ProjectDtlFkey { get; set; }
    public string? Desc { get; set; }
    public string? Manabe { get; set; }
    public int? PersonelExecuteFkey { get; set; }
    public Guid PositionGuid { get; set; }
    public Guid Guid { get; set; } = Guid.NewGuid();
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
    public Guid? ExecutorPositionGuid { get; set; }
}
