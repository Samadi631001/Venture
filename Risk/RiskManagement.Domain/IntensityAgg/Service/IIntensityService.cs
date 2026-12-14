namespace RiskManagement.Domain.IntensityAgg.Service;
public interface IIntensityService
{
    Task<bool> IsValidAsync(Intensity item);
}
