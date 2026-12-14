using Microsoft.EntityFrameworkCore;
using RiskManagement.Domain.JobHazardsHeaderAgg;
using RiskManagement.Domain.JobHazardsHeaderAgg.Service;
namespace RiskManagement.Infrastructure.Configuration.Service;
public class JobHazardsHeaderService(RiskManagementQueryContext context, IUserManagement users) : IJobHazardsHeaderService
{
    public async Task<bool> IsValidAsync(JobHazardsHeader item)
    {
        if (item.CreationDate?.Length > 10) return false;
        if (item.Title?.Length > 500) return false;
        if (item.FormDate?.Length > 10) return false;
        if (item.UnitGuid is Guid unit && !(await users.Units(default)).Any(x => x.Guid == unit)) return false;
        if (string.IsNullOrWhiteSpace(item.CreationDate) && string.IsNullOrWhiteSpace(item.Title) && item.HazarsTypeId == null && item.FormNumber == null && string.IsNullOrWhiteSpace(item.FormDate) && item.ProcessDorehHdrId == null && item.FlwProcBoxId == null && item.NormalType == null && item.TypeSend == null && item.JobHazardsPeriodId == null && item.UnitGuid == null) return false;
        if (item.HazarsTypeId != null && !await context.Set<Domain.HazardTypeAgg.HazardType>().AnyAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.HazarsTypeId)) return false;
        if (item.ProcessDorehHdrId != null && !await context.Set<Domain.ProcessDorehHdrAgg.ProcessDorehHdr>().AnyAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.ProcessDorehHdrId)) return false;
        if (item.FlwProcBoxId != null && !await context.Set<Domain.FlwProcessBoxAgg.FlwProcessBox>().AnyAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.FlwProcBoxId)) return false;
        if (item.JobHazardsPeriodId != null && !await context.Set<Domain.JobHazardsPeriodAgg.JobHazardsPeriod>().AnyAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.JobHazardsPeriodId)) return false;
        return true;
    }
}
