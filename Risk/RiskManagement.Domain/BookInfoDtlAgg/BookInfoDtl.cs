namespace RiskManagement.Domain.BookInfoDtlAgg;

public sealed class BookInfoDtl : IPositionRecord
{
    public int Id { get; set; }
    public int? BookInfoHdrFkey { get; set; }
    public int? ChemicalFkey { get; set; }
    public Guid PositionGuid { get; set; }
    public Guid Guid { get; set; } = Guid.NewGuid();
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
}
