namespace RiskManagement.Domain.ControlHeaderAgg.Service;
public interface IControlHeaderService
{
    Task<bool> IsValidAsync(ControlHeader item, int exceptId = 0);
}
