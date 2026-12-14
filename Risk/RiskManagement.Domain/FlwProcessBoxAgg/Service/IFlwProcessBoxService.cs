namespace RiskManagement.Domain.FlwProcessBoxAgg.Service;
public interface IFlwProcessBoxService
{
    Task<bool> IsValidAsync(FlwProcessBox item);
}
