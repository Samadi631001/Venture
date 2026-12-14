using RiskManagement.Infrastructure.Persistence;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.RiskAnalysisLog;
using RiskManagement.Domain.RiskAnalysisLogAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class RiskAnalysisLogQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<RiskAnalysisLogListDto>>>,
      IQueryHandlerAsync<Result<RiskAnalysisLogDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<RiskAnalysisLogComboDto>>>
{
    private IQueryable<RiskAnalysisLog> Items => context.RiskAnalysisLogs.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<RiskAnalysisLogListDto>>> Handle() =>
        Result<List<RiskAnalysisLogListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new RiskAnalysisLogListDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                Date = x.Date,
                RiskAnalysisId = x.RiskAnalysisId,
                RiskRecordId = x.RiskRecordId,
                PreviousAnalysisDate = x.PreviousAnalysisDate,
                ConsequenceBeforeId = x.ConsequenceBeforeId,
                ProbabilityBeforeId = x.ProbabilityBeforeId,
                PreviousApproachIds = x.PreviousApproachIds,
                ProcessStepId = x.ProcessStepId,
                ProcessPeriodId = x.ProcessPeriodId,
                NewAnalysisDate = x.NewAnalysisDate,
                ConsequenceAfterId = x.ConsequenceAfterId,
                NewApproachIds = x.NewApproachIds
            }).ToListAsync());

    public async Task<Result<RiskAnalysisLogDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new RiskAnalysisLogDetailDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                Date = x.Date,
                RiskAnalysisId = x.RiskAnalysisId,
                RiskRecordId = x.RiskRecordId,
                PreviousAnalysisDate = x.PreviousAnalysisDate,
                ConsequenceBeforeId = x.ConsequenceBeforeId,
                ProbabilityBeforeId = x.ProbabilityBeforeId,
                PreviousApproachIds = x.PreviousApproachIds,
                ProcessStepId = x.ProcessStepId,
                ProcessPeriodId = x.ProcessPeriodId,
                NewAnalysisDate = x.NewAnalysisDate,
                ConsequenceAfterId = x.ConsequenceAfterId,
                NewApproachIds = x.NewApproachIds
            }).SingleOrDefaultAsync();
        return dto == null ? Result<RiskAnalysisLogDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<RiskAnalysisLogDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<RiskAnalysisLogComboDto>>> IQueryHandlerAsync<Result<List<RiskAnalysisLogComboDto>>>.Handle() =>
        Result<List<RiskAnalysisLogComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new RiskAnalysisLogComboDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Title = x.Id.ToString()
            }).ToListAsync());
}
