using RiskManagement.Domain.ProcessPeriodAgg;
using RiskManagement.Domain.VentureColumnAgg;
using RiskManagement.Domain.VentureControlAgg;
using RiskManagement.Domain.WorkflowAgg;
using Epc.Domain;

namespace RiskManagement.Domain.FormDefinitionAgg;

public class FormDefinition : AuditableAggregateRootBase<int>, IAggregateRoot, IPositionRecord
{
    public FormDefinition() { }

    public FormDefinition(Guid creator, Guid positionGuid) : base(creator)
    {
        PositionGuid = positionGuid;
    }

    public void Edit(Guid creator, FormDefinition values)
    {
        Description = values.Description;
        Modified(creator);
    }

    public string? Description { get; set; }
    public Guid PositionGuid { get; set; }
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
    public List<ProcessPeriod> ProcessPeriods { get; set; } = [];
    public List<VentureColumn> VentureColumns { get; set; } = [];
    public List<VentureControl> VentureControls { get; set; } = [];
    public List<Workflow> Workflows { get; set; } = [];
}
