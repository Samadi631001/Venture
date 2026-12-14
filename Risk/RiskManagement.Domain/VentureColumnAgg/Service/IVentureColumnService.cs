namespace RiskManagement.Domain.VentureColumnAgg.Service;
public interface IVentureColumnService
{
    Task<bool> IsValidAsync(VentureColumn item);
}
