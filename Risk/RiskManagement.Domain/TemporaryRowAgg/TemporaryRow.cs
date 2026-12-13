namespace RiskManagement.Domain.TemporaryRowAgg;

public sealed class TemporaryRow : IArchiveRecord
{
    public int Id { get; set; }
    public int? SourceId { get; set; }
    public int? Teamid { get; set; }
    public int? Userid { get; set; }
    public int? Elementid { get; set; }
    public int? Phaseid { get; set; }
    public decimal? Effort { get; set; }
}
