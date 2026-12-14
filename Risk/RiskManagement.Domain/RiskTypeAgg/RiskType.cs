using RiskManagement.Domain.RiskDetailAgg;
using RiskManagement.Domain.RiskRecordAgg;
using Epc.Domain;
namespace RiskManagement.Domain.RiskTypeAgg;

public class RiskType : AuditableAggregateRootBase<int>, IAggregateRoot
{
    private RiskType() { }
    public RiskType(Guid creator, Guid position, string Title, Guid UnitGuid) : base(creator)
    {
        if (position == Guid.Empty) throw new ArgumentException(nameof(position));
        PositionGuid = position;
        SetValues(Title, UnitGuid);
    }

    public void Edit(Guid actor, string Title, Guid UnitGuid)
    {
        SetValues(Title, UnitGuid);
        Revision++;
        Modified(actor);
    }

    private void SetValues(string Title, Guid UnitGuid)
    {
        this.Title = Title.Trim();
        this.UnitGuid = UnitGuid;
    }

    public Guid PositionGuid { get; private set; }
    public long Revision { get; private set; } = 1;
    public int? LegacyId { get; private set; }
    public bool HasLegacyReferences { get; private set; }
    public void MarkImported(int id, bool referenced)
    {
        LegacyId = id;
        HasLegacyReferences = referenced;
    }
    public string Title { get; private set; } = null!;
    public Guid UnitGuid { get; private set; }
    public List<RiskRecord> RiskRecords { get; set; } = [];
    public List<RiskDetail> RiskDetails { get; set; } = [];
}
