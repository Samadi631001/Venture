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
    private IQueryable<RiskAnalysisLog> Items => context.RiskAnalysisLogRows.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<RiskAnalysisLogListDto>>> Handle() =>
        Result<List<RiskAnalysisLogListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new RiskAnalysisLogListDto(x.Id, x.Guid, x.Revision, x.Date, x.RiskAnalizeFkey, x.RiskMainFkey, x.RiskAnalizeBeforeDate, x.ConsequenceBeforeFkey, x.ProbabilityBeforeFkey, x.ApproachBeforeListFkey, x.FlwProcessBoxFkey, x.ProcessDorehHdrFkey, x.RiskAnalizeAfterDate, x.ConsequenceAfterFkey, x.ApproachAfterListFkey)).ToListAsync());

    public async Task<Result<RiskAnalysisLogDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new RiskAnalysisLogDetailDto(x.Id, x.Guid, x.Revision, x.Date, x.RiskAnalizeFkey, x.RiskMainFkey, x.RiskAnalizeBeforeDate, x.ConsequenceBeforeFkey, x.ProbabilityBeforeFkey, x.ApproachBeforeListFkey, x.FlwProcessBoxFkey, x.ProcessDorehHdrFkey, x.RiskAnalizeAfterDate, x.ConsequenceAfterFkey, x.ApproachAfterListFkey)).SingleOrDefaultAsync();
        return dto == null ? Result<RiskAnalysisLogDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<RiskAnalysisLogDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<RiskAnalysisLogComboDto>>> IQueryHandlerAsync<Result<List<RiskAnalysisLogComboDto>>>.Handle() =>
        Result<List<RiskAnalysisLogComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new RiskAnalysisLogComboDto(x.Id, x.Guid, x.Id.ToString())).ToListAsync());
}
