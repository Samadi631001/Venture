namespace RiskManagement.Domain.VentureControlStatusAgg.Service;
public interface IVentureControlStatusService
{
    Task<bool> IsValidAsync(VentureControlStatus item);
}
