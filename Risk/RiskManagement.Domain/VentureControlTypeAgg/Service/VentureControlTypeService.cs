namespace RiskManagement.Domain.VentureControlTypeAgg.Service;

public class VentureControlTypeService : IVentureControlTypeService
{
    public Task<bool> IsValidAsync(VentureControlType item)
    {
        if (item.ControlDescription?.Length > 20) return Task.FromResult(false);
        if (string.IsNullOrWhiteSpace(item.ControlDescription)) return Task.FromResult(false);
        return Task.FromResult(true);
    }
}
