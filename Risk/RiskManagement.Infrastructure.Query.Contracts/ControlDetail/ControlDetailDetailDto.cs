namespace RiskManagement.Infrastructure.Query.Contracts.ControlDetail;

public class ControlDetailDetailDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    public int? ControlHeaderId { get; set; }
    public string? StartDate { get; set; }
    public string? EndDate { get; set; }
    public int? ProjectDetailId { get; set; }
    public string? Description { get; set; }
    public string? Resources { get; set; }
    public Guid? ExecutorPositionGuid { get; set; }
}
