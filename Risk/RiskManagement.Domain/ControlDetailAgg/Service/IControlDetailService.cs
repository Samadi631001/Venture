namespace RiskManagement.Domain.ControlDetailAgg.Service;
public interface IControlDetailService
{
    Task<bool> IsValidAsync(ControlDetail item);
}
