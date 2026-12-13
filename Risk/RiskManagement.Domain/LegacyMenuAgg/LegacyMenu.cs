namespace RiskManagement.Domain.LegacyMenuAgg;

public sealed class LegacyMenu : IArchiveRecord
{
    public int Id { get; set; }
    public int PkNo { get; set; }
    public short? RADIF { get; set; }
    public int? Parent { get; set; }
    public string? Explore { get; set; }
    public int? ProgKind { get; set; }
    public string? Secad { get; set; }
    public short? Flag { get; set; }
    public bool? IsLastLevel { get; set; }
    public int? SystemId { get; set; }
}
