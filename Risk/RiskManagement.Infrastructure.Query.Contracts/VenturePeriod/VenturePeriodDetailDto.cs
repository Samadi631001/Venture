namespace RiskManagement.Infrastructure.Query.Contracts.VenturePeriod;

public class VenturePeriodDetailDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    public string? StartDate { get; set; }
    public string? EndDate { get; set; }
    public bool? ClosePeriod { get; set; }
    public string? PeriodDescription { get; set; }
    public bool? IsVisible { get; set; }
    public int? RelatedId { get; set; }
}
