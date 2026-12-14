namespace RiskManagement.Infrastructure.Query.Contracts.Complexity;

public class ComplexityComboDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public string Title { get; set; } = null!;
}
