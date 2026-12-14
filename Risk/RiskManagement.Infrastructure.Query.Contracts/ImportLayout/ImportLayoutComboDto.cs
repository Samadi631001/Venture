namespace RiskManagement.Infrastructure.Query.Contracts.ImportLayout;

public class ImportLayoutComboDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public string Title { get; set; } = null!;
}
