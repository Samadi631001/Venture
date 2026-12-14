using Microsoft.EntityFrameworkCore;
using RiskManagement.Domain.DtlStructureAgg;
using RiskManagement.Domain.DtlStructureAgg.Service;
namespace RiskManagement.Infrastructure.Configuration.Service;
public class DtlStructureService(RiskManagementQueryContext context) : IDtlStructureService
{
    public async Task<bool> IsValidAsync(DtlStructure item)
    {
        if (item.LName?.Length > 20) return false;
        if (item.FName?.Length > 50) return false;
        if (item.HdrStructureFkey == null && item.Radif == null && string.IsNullOrWhiteSpace(item.LName) && string.IsNullOrWhiteSpace(item.FName) && item.FldType == null && item.ColNo == null && item.CharCount == null && item.StartIndex == null) return false;
        if (item.HdrStructureFkey != null && !await context.Set<Domain.HdrStructureAgg.HdrStructure>().AnyAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.HdrStructureFkey)) return false;
        return true;
    }
}
