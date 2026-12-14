using Microsoft.EntityFrameworkCore;
using RiskManagement.Domain.VentureControliTypeAgg;
using RiskManagement.Domain.VentureControliTypeAgg.Service;
namespace RiskManagement.Infrastructure.Configuration.Service;
public class VentureControliTypeService() : IVentureControliTypeService
{
    public Task<bool> IsValidAsync(VentureControliType item)
    {
        if (item.VentureControliDesc?.Length > 20) return Task.FromResult(false);
        if (string.IsNullOrWhiteSpace(item.VentureControliDesc)) return Task.FromResult(false);
        return Task.FromResult(true);
    }
}
