using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.Workflow;
using RiskManagement.Domain.WorkflowAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class WorkflowQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<WorkflowListDto>>>,
      IQueryHandlerAsync<Result<WorkflowDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<WorkflowComboDto>>>
{
    private IQueryable<Workflow> Items => context.WorkflowRows.IgnoreQueryFilters().Where(x => x.PositionGuid == current.PositionGuid || x.ReceiverPositionGuid == current.PositionGuid);
    public async Task<Result<List<WorkflowListDto>>> Handle() =>
        Result<List<WorkflowListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new WorkflowListDto(x.Id, x.Guid, x.Revision, x.TblFormsFkey, x.TblMasterFkey, x.TblDetailFkey, x.FlwProcessBoxFkey, x.Date, x.Time, x.Comment, x.IsRead, x.TypeSend, x.GetDate, x.GetTime, x.SenderPositionGuid, x.ReceiverPositionGuid)).ToListAsync());

    public async Task<Result<WorkflowDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new WorkflowDetailDto(x.Id, x.Guid, x.Revision, x.TblFormsFkey, x.TblMasterFkey, x.TblDetailFkey, x.FlwProcessBoxFkey, x.Date, x.Time, x.Comment, x.IsRead, x.TypeSend, x.GetDate, x.GetTime, x.SenderPositionGuid, x.ReceiverPositionGuid)).SingleOrDefaultAsync();
        return dto == null ? Result<WorkflowDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<WorkflowDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<WorkflowComboDto>>> IQueryHandlerAsync<Result<List<WorkflowComboDto>>>.Handle() =>
        Result<List<WorkflowComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new WorkflowComboDto(x.Id, x.Guid, x.Id.ToString())).ToListAsync());
}
