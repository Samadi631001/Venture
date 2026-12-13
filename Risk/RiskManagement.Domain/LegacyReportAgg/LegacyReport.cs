namespace RiskManagement.Domain.LegacyReportAgg;

public sealed class LegacyReport : IArchiveRecord
{
    public int Id { get; set; }
    public short? RecType { get; set; }
    public int? Parent { get; set; }
    public string? Title { get; set; }
    public string? Bank { get; set; }
    public short? Banktype { get; set; }
    public string? Bankflag { get; set; }
    public string? PaperSize { get; set; }
    public short? PaperType { get; set; }
    public int? RepKind { get; set; }
    public short? Mahdudeh { get; set; }
    public bool? Allform { get; set; }
    public short? Isgroup { get; set; }
    public bool? Tarbank { get; set; }
    public string? Report { get; set; }
    public string? RepUser { get; set; }
    public short SystemId { get; set; }
}
