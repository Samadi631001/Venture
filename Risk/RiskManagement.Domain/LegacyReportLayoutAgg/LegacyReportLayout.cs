namespace RiskManagement.Domain.LegacyReportLayoutAgg;

public sealed class LegacyReportLayout : IArchiveRecord
{
    public int Id { get; set; }
    public int? SystemId { get; set; }
    public int? IdReport { get; set; }
    public string? StrReport { get; set; }
    public int? RadifReport { get; set; }
}
