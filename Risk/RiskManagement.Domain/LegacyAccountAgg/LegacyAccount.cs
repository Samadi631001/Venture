namespace RiskManagement.Domain.LegacyAccountAgg;

public sealed class LegacyAccount : IArchiveRecord
{
    public int Id { get; set; }
    public int GPFKey { get; set; }
    public int FkPersoneli { get; set; }
    public string UserName { get; set; } = null!;
    public short? GroupWorkId { get; set; }
    public string? GpAccessForm { get; set; }
    public string? StrProcBoxPersen { get; set; }
}
