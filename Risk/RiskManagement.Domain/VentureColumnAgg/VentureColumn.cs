using RiskManagement.Domain.CompatibilityAgg;
using RiskManagement.Domain.FormDefinitionAgg;
using RiskManagement.Domain.IntensityAgg;
using RiskManagement.Domain.VentureProbabilityAgg;
using Epc.Domain;

namespace RiskManagement.Domain.VentureColumnAgg;

public class VentureColumn : AuditableAggregateRootBase<int>, IAggregateRoot, IPositionRecord
{
    public VentureColumn() { }

    public VentureColumn(Guid creator, Guid positionGuid) : base(creator)
    {
        PositionGuid = positionGuid;
    }

    public void Edit(Guid creator, VentureColumn values)
    {
        Title = values.Title;
        FormDefinitionId = values.FormDefinitionId;
        Modified(creator);
    }

    public string? Title { get; set; }
    public int? FormDefinitionId { get; set; }
    public Guid PositionGuid { get; set; }
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
    public List<VentureProbability> VentureProbabilities { get; set; } = [];
    public List<Intensity> Intensities { get; set; } = [];
    public List<Compatibility> Compatibilities { get; set; } = [];
    public FormDefinition? FormDefinition { get; set; }
}
