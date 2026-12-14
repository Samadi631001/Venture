namespace RiskManagement.Infrastructure.Query.Contracts.IdentificationManagementComment;

public class IdentificationManagementCommentComboDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public string Title { get; set; } = null!;
}
