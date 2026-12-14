using Microsoft.EntityFrameworkCore;
using RiskManagement.Domain.JobHazardsAgentAgg;
using RiskManagement.Domain.JobHazardsAgentAgg.Service;
namespace RiskManagement.Infrastructure.Configuration.Service;
public class JobHazardsAgentService(RiskManagementQueryContext context) : IJobHazardsAgentService
{
    public async Task<bool> IsValidAsync(JobHazardsAgent item)
    {
        if (item.Title?.Length > 1000) return false;
        if (string.IsNullOrWhiteSpace(item.Title)) return false;
        if (item.JobHazardsHdrId is null) return false;
        if (item.CreationDate?.Length > 10) return false;
        if (item.JobHazardsHdrId != null && !await context.Set<Domain.JobHazardsHeaderAgg.JobHazardsHeader>().AnyAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.JobHazardsHdrId)) return false;
        return true;
    }
}
