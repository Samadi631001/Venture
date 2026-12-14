namespace RiskManagement.Domain.VentureControliTypeAgg.Service;
public interface IVentureControliTypeService
{
    Task<bool> IsValidAsync(VentureControliType item);
}
