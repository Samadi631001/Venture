namespace RiskManagement.Infrastructure.Query.Contracts.RiskGrade;

public class RiskGradeComboDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public string Title { get; set; } = null!;
}
