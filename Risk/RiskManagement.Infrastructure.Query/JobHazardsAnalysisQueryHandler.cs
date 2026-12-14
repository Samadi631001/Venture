using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.JobHazardsAnalysis;
using RiskManagement.Domain.JobHazardsAnalysisAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class JobHazardsAnalysisQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<JobHazardsAnalysisListDto>>>,
      IQueryHandlerAsync<Result<JobHazardsAnalysisDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<JobHazardsAnalysisComboDto>>>
{
    private IQueryable<JobHazardsAnalysis> Items => context.JobHazardsAnalysisRows.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<JobHazardsAnalysisListDto>>> Handle() =>
        Result<List<JobHazardsAnalysisListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new JobHazardsAnalysisListDto(x.Id, x.Guid, x.Revision, x.JobHazardsHdrId, x.TblProbabilityId, x.IntensityId, x.CreationDate, x.JobHazardsPeriodId, x.TypeSend)).ToListAsync());

    public async Task<Result<JobHazardsAnalysisDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new JobHazardsAnalysisDetailDto(x.Id, x.Guid, x.Revision, x.JobHazardsHdrId, x.TblProbabilityId, x.IntensityId, x.CreationDate, x.JobHazardsPeriodId, x.TypeSend)).SingleOrDefaultAsync();
        return dto == null ? Result<JobHazardsAnalysisDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<JobHazardsAnalysisDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<JobHazardsAnalysisComboDto>>> IQueryHandlerAsync<Result<List<JobHazardsAnalysisComboDto>>>.Handle() =>
        Result<List<JobHazardsAnalysisComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new JobHazardsAnalysisComboDto(x.Id, x.Guid, x.Id.ToString())).ToListAsync());
}
