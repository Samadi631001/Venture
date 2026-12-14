using RiskManagement.Infrastructure.Persistence;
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
    private IQueryable<Workflow> Items => context.Workflows.IgnoreQueryFilters().Where(x => x.PositionGuid == current.PositionGuid || x.ReceiverPositionGuid == current.PositionGuid);
    public async Task<Result<List<WorkflowListDto>>> Handle() =>
        Result<List<WorkflowListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new WorkflowListDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                FormDefinitionId = x.FormDefinitionId,
                MasterId = x.MasterId,
                DetailId = x.DetailId,
                ProcessStepId = x.ProcessStepId,
                Date = x.Date,
                Time = x.Time,
                Comment = x.Comment,
                IsRead = x.IsRead,
                SendType = x.SendType,
                ReceivedDate = x.ReceivedDate,
                ReceivedTime = x.ReceivedTime,
                SenderPositionGuid = x.SenderPositionGuid,
                ReceiverPositionGuid = x.ReceiverPositionGuid
            }).ToListAsync());

    public async Task<Result<WorkflowDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new WorkflowDetailDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                FormDefinitionId = x.FormDefinitionId,
                MasterId = x.MasterId,
                DetailId = x.DetailId,
                ProcessStepId = x.ProcessStepId,
                Date = x.Date,
                Time = x.Time,
                Comment = x.Comment,
                IsRead = x.IsRead,
                SendType = x.SendType,
                ReceivedDate = x.ReceivedDate,
                ReceivedTime = x.ReceivedTime,
                SenderPositionGuid = x.SenderPositionGuid,
                ReceiverPositionGuid = x.ReceiverPositionGuid
            }).SingleOrDefaultAsync();
        return dto == null ? Result<WorkflowDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<WorkflowDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<WorkflowComboDto>>> IQueryHandlerAsync<Result<List<WorkflowComboDto>>>.Handle() =>
        Result<List<WorkflowComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new WorkflowComboDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Title = x.Id.ToString()
            }).ToListAsync());
}
