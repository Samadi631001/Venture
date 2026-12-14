namespace RiskManagement.Infrastructure.Query.Contracts.ImportField;

public class ImportFieldComboDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public string Title { get; set; } = null!;
}
