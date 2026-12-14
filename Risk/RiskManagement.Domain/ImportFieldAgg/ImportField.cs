using RiskManagement.Domain.ImportLayoutAgg;
using Epc.Domain;

namespace RiskManagement.Domain.ImportFieldAgg;

public class ImportField : AuditableAggregateRootBase<int>, IAggregateRoot, IPositionRecord
{
    public ImportField() { }

    public ImportField(Guid creator, Guid positionGuid) : base(creator)
    {
        PositionGuid = positionGuid;
    }

    public void Edit(Guid creator, ImportField values)
    {
        ImportLayoutId = values.ImportLayoutId;
        RowNumber = values.RowNumber;
        LName = values.LName;
        FName = values.FName;
        FieldType = values.FieldType;
        ColumnNumber = values.ColumnNumber;
        CharacterCount = values.CharacterCount;
        StartIndex = values.StartIndex;
        Modified(creator);
    }

    public int? ImportLayoutId { get; set; }
    public int? RowNumber { get; set; }
    public string? LName { get; set; }
    public string? FName { get; set; }
    public short? FieldType { get; set; }
    public int? ColumnNumber { get; set; }
    public int? CharacterCount { get; set; }
    public int? StartIndex { get; set; }
    public Guid PositionGuid { get; set; }
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
    public ImportLayout? ImportLayout { get; set; }
}
