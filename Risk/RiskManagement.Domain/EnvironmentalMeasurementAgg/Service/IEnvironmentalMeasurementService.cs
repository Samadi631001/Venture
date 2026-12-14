namespace RiskManagement.Domain.EnvironmentalMeasurementAgg.Service;
public interface IEnvironmentalMeasurementService
{
    Task<bool> IsValidAsync(EnvironmentalMeasurement item);
}
