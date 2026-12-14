namespace RiskManagement.Infrastructure.Query.Contracts.RiskIdentification;

public class RiskIdentificationComboDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public string Title { get; set; } = null!;
}
