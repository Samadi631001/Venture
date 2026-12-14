namespace RiskManagement.Domain.VentureControlStatusAgg.Service;

public class VentureControlStatusService : IVentureControlStatusService
{
    public Task<bool> IsValidAsync(VentureControlStatus item)
    {
        if (item.Description?.Length > 50) return Task.FromResult(false);
        if (string.IsNullOrWhiteSpace(item.Description)) return Task.FromResult(false);
        return Task.FromResult(true);
    }
}
