namespace RiskManagement.Domain.EnvironmentalParameterAgg.Service;
public interface IEnvironmentalParameterService
{
    Task<bool> IsValidAsync(EnvironmentalParameter item);
}
