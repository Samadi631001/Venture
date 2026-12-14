namespace RiskManagement.Infrastructure.Query.Contracts.EnvironmentalMeasurement;

public class EnvironmentalMeasurementComboDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public string Title { get; set; } = null!;
}
