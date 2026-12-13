namespace RiskManagement.Domain.PersConvertAgg;

public sealed class PersConvert : IArchiveRecord
{
    public int Id { get; set; }
    public int? PersOldNo { get; set; }
    public int? PersNewNo { get; set; }
}
