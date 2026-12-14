namespace RiskManagement.Infrastructure.Query.Contracts.RiskRecord;

public class RiskRecordComboDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public string Title { get; set; } = null!;
}
