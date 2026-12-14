namespace RiskManagement.Domain.VentureResponseAgg.Service;
public interface IVentureResponseService
{
    Task<bool> IsValidAsync(VentureResponse item);
}
