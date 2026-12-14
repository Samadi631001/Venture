namespace RiskManagement.Domain.VentureControliAgg.Service;
public interface IVentureControliService
{
    Task<bool> IsValidAsync(VentureControli item);
}
