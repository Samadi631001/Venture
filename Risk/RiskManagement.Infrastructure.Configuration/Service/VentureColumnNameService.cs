using Microsoft.EntityFrameworkCore;
using RiskManagement.Domain.VentureColumnNameAgg;
using RiskManagement.Domain.VentureColumnNameAgg.Service;
namespace RiskManagement.Infrastructure.Configuration.Service;
public class VentureColumnNameService(RiskManagementQueryContext context) : IVentureColumnNameService
{
    public async Task<bool> IsValidAsync(VentureColumnName item)
    {
        if (item.Title?.Length > 100) return false;
        if (string.IsNullOrWhiteSpace(item.Title)) return false;
        if (item.TblFormsId != null && !await context.Set<Domain.FormDefinitionAgg.FormDefinition>().AnyAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.TblFormsId)) return false;
        return true;
    }
}
