using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.RiskAnalysis;
using RiskManagement.Domain.RiskAnalysisAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class RiskAnalysisQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<RiskAnalysisListDto>>>,
      IQueryHandlerAsync<Result<RiskAnalysisDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<RiskAnalysisComboDto>>>
{
    private IQueryable<RiskAnalysis> Items => context.RiskAnalysisRows.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<RiskAnalysisListDto>>> Handle() =>
        Result<List<RiskAnalysisListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new RiskAnalysisListDto(x.Id, x.Guid, x.Revision, x.Date, x.No, x.RiskMainFkey, x.ConsequenceFkey, x.ProbabilityFkey, x.ApproachListFkey, x.FlwProcessBoxFkey, x.ProcessDorehHdrFkey)).ToListAsync());

    public async Task<Result<RiskAnalysisDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new RiskAnalysisDetailDto(x.Id, x.Guid, x.Revision, x.Date, x.No, x.RiskMainFkey, x.ConsequenceFkey, x.ProbabilityFkey, x.ApproachListFkey, x.FlwProcessBoxFkey, x.ProcessDorehHdrFkey)).SingleOrDefaultAsync();
        return dto == null ? Result<RiskAnalysisDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<RiskAnalysisDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<RiskAnalysisComboDto>>> IQueryHandlerAsync<Result<List<RiskAnalysisComboDto>>>.Handle() =>
        Result<List<RiskAnalysisComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new RiskAnalysisComboDto(x.Id, x.Guid, x.Id.ToString())).ToListAsync());
}
