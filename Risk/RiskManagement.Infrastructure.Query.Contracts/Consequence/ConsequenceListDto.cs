namespace RiskManagement.Infrastructure.Query.Contracts.Consequence;

public class ConsequenceListDto
{
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    public string Title { get; set; } = null!;
    public int Number { get; set; }
    public string? LatinDesc { get; set; }
    public string? Comment { get; set; }
    public int IsActive { get; set; }
    public DateTime Created { get; set; }
}
