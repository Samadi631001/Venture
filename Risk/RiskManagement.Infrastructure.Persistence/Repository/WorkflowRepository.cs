// EPC IRepository annotates filtered rows as nullable while BaseRepository returns non-null rows.
#nullable disable
using RiskManagement.Domain.WorkflowAgg;
using Epc.EntityFramework;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Persistence.Repository;
public class WorkflowRepository : BaseRepository<int, Workflow>, IWorkflowRepository
{
    private readonly DbContext commandContext;
    private readonly IPositionContext current;
    private readonly WorkflowRoutes routes;
    public WorkflowRepository(DbContext context, IPositionContext current, WorkflowRoutes routes) : base(context)
    {
        commandContext = context;
        this.current = current;
        this.routes = routes;
    }

    public Task<DocumentFlow> GetFlowAsync(string kind, Guid guid) =>
        DocumentFlowReader.Load(commandContext,current,routes,kind,guid);

    public Task<bool> PrepareStepAsync(DocumentFlow flow, Workflow step) =>
        ((RiskManagementCommandContext)commandContext).PrepareStepAsync(flow,step);

    // Receiver may acknowledge only its own incoming row, without editing sender data.
    public async Task<bool> MarkReadAsync(Guid guid, long revision, Guid receiver, string date, string time)
    {
        if (receiver == Guid.Empty) return false;
        return await commandContext.Set<Workflow>().IgnoreQueryFilters()
            .Where(x => x.Guid == guid && x.Revision == revision &&
                        x.ReceiverPositionGuid == receiver && x.IsRead != true)
            .ExecuteUpdateAsync(set => set.SetProperty(x => x.IsRead, true)
                .SetProperty(x => x.ReceivedDate, date).SetProperty(x => x.ReceivedTime, time)
                .SetProperty(x => x.Revision, x => x.Revision + 1)) == 1;
    }
}
