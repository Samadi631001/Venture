namespace RiskManagement.Domain.EnvironmentalAspectAgg.Service;
public interface IEnvironmentalAspectService
{
    Task<bool> IsValidAsync(EnvironmentalAspect item, int exceptId = 0);
}
