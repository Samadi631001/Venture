namespace RiskManagement.Domain.JySheetAgg;

public sealed class JySheet : IArchiveRecord
{
    public int Id { get; set; }
    public double? TypID { get; set; }
    public string? TypDesc { get; set; }
    public string? Comment1 { get; set; }
    public string? Comment2 { get; set; }
}
