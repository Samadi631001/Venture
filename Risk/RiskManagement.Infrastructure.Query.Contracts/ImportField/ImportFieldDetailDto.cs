namespace RiskManagement.Infrastructure.Query.Contracts.ImportField;

public class ImportFieldDetailDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    public int? ImportLayoutId { get; set; }
    public int? RowNumber { get; set; }
    public string? LName { get; set; }
    public string? FName { get; set; }
    public short? FieldType { get; set; }
    public int? ColumnNumber { get; set; }
    public int? CharacterCount { get; set; }
    public int? StartIndex { get; set; }
}
