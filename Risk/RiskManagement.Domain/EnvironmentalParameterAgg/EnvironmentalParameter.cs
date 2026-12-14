using RiskManagement.Domain.EnvironmentalMeasurementAgg;
using Epc.Domain;

namespace RiskManagement.Domain.EnvironmentalParameterAgg;

public class EnvironmentalParameter : AuditableAggregateRootBase<int>, IAggregateRoot, IPositionRecord
{
    public EnvironmentalParameter() { }

    public EnvironmentalParameter(Guid creator, Guid positionGuid) : base(creator)
    {
        PositionGuid = positionGuid;
    }

    public void Edit(Guid creator, EnvironmentalParameter values)
    {
        Parent = values.Parent;
        LevelNo = values.LevelNo;
        Code = values.Code;
        IsLastLevel = values.IsLastLevel;
        Title = values.Title;
        Score = values.Score;
        TotalCode = values.TotalCode;
        PollutantTitle = values.PollutantTitle;
        MeasuringUnit = values.MeasuringUnit;
        AcceptableLimit = values.AcceptableLimit;
        Modified(creator);
    }

    public int? Parent { get; set; }
    public int? LevelNo { get; set; }
    public int? Code { get; set; }
    public bool? IsLastLevel { get; set; }
    public string? Title { get; set; }
    public double? Score { get; set; }
    public string? TotalCode { get; set; }
    public string? PollutantTitle { get; set; }
    public string? MeasuringUnit { get; set; }
    public string? AcceptableLimit { get; set; }
    public Guid PositionGuid { get; set; }
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
    public List<EnvironmentalMeasurement> EnvironmentalMeasurements { get; set; } = [];
}
