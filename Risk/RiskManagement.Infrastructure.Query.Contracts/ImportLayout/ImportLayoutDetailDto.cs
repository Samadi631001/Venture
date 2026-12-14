namespace RiskManagement.Infrastructure.Query.Contracts.ImportLayout;

public class ImportLayoutDetailDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    public string? Description { get; set; }
    public string? Separator { get; set; }
    public short? FileType { get; set; }
}
