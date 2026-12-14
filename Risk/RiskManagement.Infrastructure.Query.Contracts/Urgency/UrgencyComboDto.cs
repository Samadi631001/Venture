namespace RiskManagement.Infrastructure.Query.Contracts.Urgency;

public class UrgencyComboDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public string Title { get; set; } = null!;
}
