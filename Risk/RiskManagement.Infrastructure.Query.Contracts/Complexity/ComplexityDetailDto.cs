namespace RiskManagement.Infrastructure.Query.Contracts.Complexity;

public class ComplexityDetailDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    public string? ComplexityDescription { get; set; }
    public int? ComplexityNumber { get; set; }
}
