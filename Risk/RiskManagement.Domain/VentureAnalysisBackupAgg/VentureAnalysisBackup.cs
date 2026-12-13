namespace RiskManagement.Domain.VentureAnalysisBackupAgg;

public sealed class VentureAnalysisBackup : IArchiveRecord
{
    public int Id { get; set; }
    public int VentureAnalizePkey { get; set; }
    public int? VentureFkey { get; set; }
    public string? CreationDate { get; set; }
    public int? TblProbabilityFkey { get; set; }
    public int? IntensityFkey { get; set; }
    public int? CompatibilityFkey { get; set; }
    public int? ComplexityFkey { get; set; }
    public int? ImediacyFkey { get; set; }
    public int? DuranceFkey { get; set; }
    public int? PersoneliFkey { get; set; }
}
