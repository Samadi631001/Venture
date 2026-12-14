namespace RiskManagement.Infrastructure.Query.Contracts.IdentificationManagementComment;

public class IdentificationManagementCommentDetailDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    public string? Description { get; set; }
    public int? RiskIdentificationId { get; set; }
}
