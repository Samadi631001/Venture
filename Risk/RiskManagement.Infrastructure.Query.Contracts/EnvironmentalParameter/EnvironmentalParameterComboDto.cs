namespace RiskManagement.Infrastructure.Query.Contracts.EnvironmentalParameter;

public class EnvironmentalParameterComboDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public string Title { get; set; } = null!;
}
