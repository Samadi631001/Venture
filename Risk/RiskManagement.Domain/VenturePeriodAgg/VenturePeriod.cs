using RiskManagement.Domain.VentureAgg;
using RiskManagement.Domain.VentureAnalysisAgg;
using Epc.Domain;

namespace RiskManagement.Domain.VenturePeriodAgg;

public class VenturePeriod : AuditableAggregateRootBase<int>, IAggregateRoot, IPositionRecord
{
    public VenturePeriod() { }

    public VenturePeriod(Guid creator, Guid positionGuid) : base(creator)
    {
        PositionGuid = positionGuid;
    }

    public void Edit(Guid creator, VenturePeriod values)
    {
        StartDate = values.StartDate;
        EndDate = values.EndDate;
        ClosePeriod = values.ClosePeriod;
        PeriodDescription = values.PeriodDescription;
        IsVisible = values.IsVisible;
        RelatedId = values.RelatedId;
        Modified(creator);
    }

    public string? StartDate { get; set; }
    public string? EndDate { get; set; }
    public bool? ClosePeriod { get; set; }
    public string? PeriodDescription { get; set; }
    public bool? IsVisible { get; set; }
    public int? RelatedId { get; set; }
    public Guid PositionGuid { get; set; }
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
    public List<VentureAnalysis> VentureAnalyses { get; set; } = [];
    public List<Venture> Ventures { get; set; } = [];
}
