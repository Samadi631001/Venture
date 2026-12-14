namespace RiskManagement.Domain.VentureControliStateAgg.Service;
public interface IVentureControliStateService
{
    Task<bool> IsValidAsync(VentureControliState item);
}
