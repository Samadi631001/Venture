using RiskManagement.Domain.JobHazardAnalysisAgg;
using RiskManagement.Domain.VentureAnalysisAgg;
using RiskManagement.Domain.VentureColumnAgg;
using Epc.Domain;

namespace RiskManagement.Domain.IntensityAgg;

public class Intensity : AuditableAggregateRootBase<int>, IAggregateRoot, IPositionRecord
{
    public Intensity() { }

    public Intensity(Guid creator, Guid positionGuid) : base(creator)
    {
        PositionGuid = positionGuid;
    }

    public void Edit(Guid creator, Intensity values)
    {
        IntensityFactor = values.IntensityFactor;
        IntensityTitle = values.IntensityTitle;
        IntensityRange = values.IntensityRange;
        VentureColumnId = values.VentureColumnId;
        VentureType = values.VentureType;
        Modified(creator);
    }

    public int? IntensityFactor { get; set; }
    public string? IntensityTitle { get; set; }
    public string? IntensityRange { get; set; }
    public int? VentureColumnId { get; set; }
    public short? VentureType { get; set; }
    public Guid PositionGuid { get; set; }
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
    public List<VentureAnalysis> VentureAnalyses { get; set; } = [];
    public VentureColumn? VentureColumn { get; set; }
    public List<JobHazardAnalysis> JobHazardAnalyses { get; set; } = [];
}
