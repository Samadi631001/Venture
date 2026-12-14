namespace RiskManagement.Domain.EnvironmentalActivityAgg.Service;
public interface IEnvironmentalActivityService
{
    Task<bool> IsValidAsync(EnvironmentalActivity item, int exceptId = 0);
}
