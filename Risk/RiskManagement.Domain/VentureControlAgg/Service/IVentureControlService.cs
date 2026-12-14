namespace RiskManagement.Domain.VentureControlAgg.Service;
public interface IVentureControlService
{
    Task<bool> IsValidAsync(VentureControl item);
}
