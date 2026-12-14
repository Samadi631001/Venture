using RiskManagement.Infrastructure.Persistence;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.RiskHeader;
using RiskManagement.Domain.RiskHeaderAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class RiskHeaderQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<RiskHeaderListDto>>>,
      IQueryHandlerAsync<Result<RiskHeaderDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<RiskHeaderComboDto>>>
{
    private IQueryable<RiskHeader> Items => context.RiskHeaders.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<RiskHeaderListDto>>> Handle() =>
        Result<List<RiskHeaderListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new RiskHeaderListDto
            {
                Stage = context.Workflows.IgnoreQueryFilters()
                    .Where(w => w.DocumentKind=="RiskHeader" && w.DocumentGuid==x.Guid)
                    .OrderByDescending(w => w.Sequence).Select(w => w.Stage).FirstOrDefault() ?? 1,
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                Date = x.Date,
                Number = x.Number,
                ProcessStepId = x.ProcessStepId,
                ProcessPeriodId = x.ProcessPeriodId,
                RiskAssessmentFormId = x.RiskAssessmentFormId,
                ExternalFormHeaderId = x.ExternalFormHeaderId,
                UnitGuid = x.UnitGuid
            }).ToListAsync());

    public async Task<Result<RiskHeaderDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new RiskHeaderDetailDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                Date = x.Date,
                Number = x.Number,
                ProcessStepId = x.ProcessStepId,
                ProcessPeriodId = x.ProcessPeriodId,
                RiskAssessmentFormId = x.RiskAssessmentFormId,
                ExternalFormHeaderId = x.ExternalFormHeaderId,
                UnitGuid = x.UnitGuid
            }).SingleOrDefaultAsync();
        return dto == null ? Result<RiskHeaderDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<RiskHeaderDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<RiskHeaderComboDto>>> IQueryHandlerAsync<Result<List<RiskHeaderComboDto>>>.Handle() =>
        Result<List<RiskHeaderComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new RiskHeaderComboDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Title = x.Id.ToString()
            }).ToListAsync());
}
