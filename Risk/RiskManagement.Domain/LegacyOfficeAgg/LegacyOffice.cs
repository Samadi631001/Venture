namespace RiskManagement.Domain.LegacyOfficeAgg;

public sealed class LegacyOffice : IArchiveRecord
{
    public int Id { get; set; }
    public string? OfficeName { get; set; }
    public int? ParentID { get; set; }
    public int? Level { get; set; }
    public int? VahedKol { get; set; }
    public string? Officenamekol { get; set; }
}
