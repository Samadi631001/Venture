namespace RiskManagement.Domain.VentureResponsibilityAgg.Service;
public interface IVentureResponsibilityService
{
    Task<bool> IsValidAsync(VentureResponsibility item, int exceptId = 0);
}
