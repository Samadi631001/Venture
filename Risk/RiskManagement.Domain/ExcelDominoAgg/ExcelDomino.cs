namespace RiskManagement.Domain.ExcelDominoAgg;

public sealed class ExcelDomino : IArchiveRecord
{
    public int Id { get; set; }
    public double? VentureAnalizePkey { get; set; }
    public double? AffectDomainScore { get; set; }
    public double? DominoAffectScore { get; set; }
}
