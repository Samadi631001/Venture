namespace RiskManagement.Domain.LegacyGroupAgg;

public sealed class LegacyGroup : IArchiveRecord
{
    public int Id { get; set; }
    public string GPTitle { get; set; } = null!;
    public string? GPAccess { get; set; }
    public short? GPTYPE { get; set; }
    public int? SystemId { get; set; }
    public string? StrProcBox { get; set; }
}
