namespace RiskManagement.Domain.VentureAgentAgg.Service;
public interface IVentureAgentService
{
    Task<bool> IsValidAsync(VentureAgent item);
}
