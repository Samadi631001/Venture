using RiskManagement.Domain.ImportFieldAgg;
using Epc.Domain;

namespace RiskManagement.Domain.ImportLayoutAgg;

public class ImportLayout : AuditableAggregateRootBase<int>, IAggregateRoot, IPositionRecord
{
    public ImportLayout() { }

    public ImportLayout(Guid creator, Guid positionGuid) : base(creator)
    {
        PositionGuid = positionGuid;
    }

    public void Edit(Guid creator, ImportLayout values)
    {
        Description = values.Description;
        Separator = values.Separator;
        FileType = values.FileType;
        Modified(creator);
    }

    public string? Description { get; set; }
    public string? Separator { get; set; }
    public short? FileType { get; set; }
    public Guid PositionGuid { get; set; }
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
    public List<ImportField> ImportFields { get; set; } = [];
}
