namespace RiskManagement.Domain.BookInfoHdrAgg;

public sealed class BookInfoHdr : IPositionRecord
{
    public int Id { get; set; }
    public string? DateEdit { get; set; }
    public string? Desc { get; set; }
    public int? PreparatorFkey { get; set; }
    public int? ApprovedFkey { get; set; }
    public int? AuthorizedFkey { get; set; }
    public string? Number { get; set; }
    public string? Date { get; set; }
    public string? Iso { get; set; }
    public int? PersoneliFkey { get; set; }
    public Guid PositionGuid { get; set; }
    public Guid Guid { get; set; } = Guid.NewGuid();
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
}
