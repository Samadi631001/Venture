namespace RiskManagement.Infrastructure.Query.Contracts.IdentificationControlComment;

public class IdentificationControlCommentComboDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public string Title { get; set; } = null!;
}
