using Microsoft.EntityFrameworkCore;
using RiskManagement.Domain.VentureControliStateAgg;
using RiskManagement.Domain.VentureControliStateAgg.Service;
namespace RiskManagement.Infrastructure.Configuration.Service;
public class VentureControliStateService() : IVentureControliStateService
{
    public Task<bool> IsValidAsync(VentureControliState item)
    {
        if (item.Description?.Length > 50) return Task.FromResult(false);
        if (string.IsNullOrWhiteSpace(item.Description)) return Task.FromResult(false);
        return Task.FromResult(true);
    }
}
