namespace RiskManagement.Infrastructure.Query.Contracts.IdentificationControlComment;

public class IdentificationControlCommentDetailDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    public string? Description { get; set; }
    public int? RiskIdentificationId { get; set; }
}
