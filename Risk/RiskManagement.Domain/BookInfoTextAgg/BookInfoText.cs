namespace RiskManagement.Domain.BookInfoTextAgg;

public sealed class BookInfoText : IPositionRecord
{
    public int Id { get; set; }
    public int? BookInfoDtlFkey { get; set; }
    public byte[]? Desc { get; set; }
    public Guid PositionGuid { get; set; }
    public Guid Guid { get; set; } = Guid.NewGuid();
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
}
