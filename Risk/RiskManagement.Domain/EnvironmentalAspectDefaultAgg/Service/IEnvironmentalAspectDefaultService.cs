namespace RiskManagement.Domain.EnvironmentalAspectDefaultAgg.Service;
public interface IEnvironmentalAspectDefaultService
{
    Task<bool> IsValidAsync(EnvironmentalAspectDefault item);
}
