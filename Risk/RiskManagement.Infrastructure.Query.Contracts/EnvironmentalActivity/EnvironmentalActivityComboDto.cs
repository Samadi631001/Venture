namespace RiskManagement.Infrastructure.Query.Contracts.EnvironmentalActivity;

public class EnvironmentalActivityComboDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public string Title { get; set; } = null!;
}
