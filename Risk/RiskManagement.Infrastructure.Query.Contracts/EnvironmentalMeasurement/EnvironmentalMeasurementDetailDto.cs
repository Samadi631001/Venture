namespace RiskManagement.Infrastructure.Query.Contracts.EnvironmentalMeasurement;

public class EnvironmentalMeasurementDetailDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    public int? EnvironmentalParameterId { get; set; }
    public int? ParameterQtyFeatureEffectsId { get; set; }
    public int? EnvironmentalAssessmentDetailId { get; set; }
    public double? Amount { get; set; }
    public string? EnvironmentalParameterGuid { get; set; }
}
