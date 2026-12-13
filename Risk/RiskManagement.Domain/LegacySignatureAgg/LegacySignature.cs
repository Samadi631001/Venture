namespace RiskManagement.Domain.LegacySignatureAgg;

public sealed class LegacySignature : IArchiveRecord
{
    public int Id { get; set; }
    public int? FKPersNov { get; set; }
    public byte[]? Picture { get; set; }
    public byte[]? Picture2 { get; set; }
    public int? FkIDPerson { get; set; }
}
