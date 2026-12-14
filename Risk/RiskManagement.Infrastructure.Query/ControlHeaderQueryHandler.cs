using RiskManagement.Infrastructure.Persistence;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.ControlHeader;
using RiskManagement.Domain.ControlHeaderAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class ControlHeaderQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<ControlHeaderListDto>>>,
      IQueryHandlerAsync<Result<ControlHeaderDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<ControlHeaderComboDto>>>
{
    private IQueryable<ControlHeader> Items => context.ControlHeaders.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<ControlHeaderListDto>>> Handle() =>
        Result<List<ControlHeaderListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new ControlHeaderListDto
            {
                Stage = context.Workflows.IgnoreQueryFilters()
                    .Where(w => w.DocumentKind=="ControlHeader" && w.DocumentGuid==x.Guid)
                    .OrderByDescending(w => w.Sequence).Select(w => w.Stage).FirstOrDefault() ?? 1,
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                Date = x.Date,
                ProjectId = x.ProjectId,
                ProcessStepId = x.ProcessStepId,
                ProcessPeriodId = x.ProcessPeriodId,
                Number = x.Number,
                RiskDetailId = x.RiskDetailId,
                RiskHeaderId = x.RiskHeaderId
            }).ToListAsync());

    public async Task<Result<ControlHeaderDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new ControlHeaderDetailDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                Date = x.Date,
                ProjectId = x.ProjectId,
                ProcessStepId = x.ProcessStepId,
                ProcessPeriodId = x.ProcessPeriodId,
                Number = x.Number,
                RiskDetailId = x.RiskDetailId,
                RiskHeaderId = x.RiskHeaderId
            }).SingleOrDefaultAsync();
        return dto == null ? Result<ControlHeaderDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<ControlHeaderDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<ControlHeaderComboDto>>> IQueryHandlerAsync<Result<List<ControlHeaderComboDto>>>.Handle() =>
        Result<List<ControlHeaderComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new ControlHeaderComboDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Title = x.Id.ToString()
            }).ToListAsync());
}
