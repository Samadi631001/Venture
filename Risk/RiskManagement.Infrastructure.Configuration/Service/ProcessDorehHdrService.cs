using Microsoft.EntityFrameworkCore;
using RiskManagement.Domain.ProcessDorehHdrAgg;
using RiskManagement.Domain.ProcessDorehHdrAgg.Service;
namespace RiskManagement.Infrastructure.Configuration.Service;
public class ProcessDorehHdrService(RiskManagementQueryContext context) : IProcessDorehHdrService
{
    public async Task<bool> IsValidAsync(ProcessDorehHdr item)
    {
        if (item.Desc?.Length > 100) return false;
        if (string.IsNullOrWhiteSpace(item.Desc)) return false;
        if (item.TblFormsFkey != null && !await context.Set<Domain.FormDefinitionAgg.FormDefinition>().AnyAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.TblFormsFkey)) return false;
        return true;
    }
}
