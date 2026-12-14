namespace RiskManagement.Domain.VentureControlTypeAgg.Service;
public interface IVentureControlTypeService
{
    Task<bool> IsValidAsync(VentureControlType item);
}
