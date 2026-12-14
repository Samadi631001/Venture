namespace RiskManagement.Infrastructure.Query.Contracts.RiskFormPermission;

public class RiskFormPermissionDetailDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    public int? RiskAssessmentFormId { get; set; }
}
