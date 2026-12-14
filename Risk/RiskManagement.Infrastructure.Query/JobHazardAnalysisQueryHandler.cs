using RiskManagement.Infrastructure.Persistence;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.JobHazardAnalysis;
using RiskManagement.Domain.JobHazardAnalysisAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class JobHazardAnalysisQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<JobHazardAnalysisListDto>>>,
      IQueryHandlerAsync<Result<JobHazardAnalysisDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<JobHazardAnalysisComboDto>>>
{
    private IQueryable<JobHazardAnalysis> Items => context.JobHazardAnalyses.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<JobHazardAnalysisListDto>>> Handle() =>
        Result<List<JobHazardAnalysisListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new JobHazardAnalysisListDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                JobHazardId = x.JobHazardId,
                VentureProbabilityId = x.VentureProbabilityId,
                IntensityId = x.IntensityId,
                CreationDate = x.CreationDate,
                JobHazardPeriodId = x.JobHazardPeriodId,
                SendType = x.SendType
            }).ToListAsync());

    public async Task<Result<JobHazardAnalysisDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new JobHazardAnalysisDetailDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                JobHazardId = x.JobHazardId,
                VentureProbabilityId = x.VentureProbabilityId,
                IntensityId = x.IntensityId,
                CreationDate = x.CreationDate,
                JobHazardPeriodId = x.JobHazardPeriodId,
                SendType = x.SendType
            }).SingleOrDefaultAsync();
        return dto == null ? Result<JobHazardAnalysisDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<JobHazardAnalysisDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<JobHazardAnalysisComboDto>>> IQueryHandlerAsync<Result<List<JobHazardAnalysisComboDto>>>.Handle() =>
        Result<List<JobHazardAnalysisComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new JobHazardAnalysisComboDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Title = x.Id.ToString()
            }).ToListAsync());
}
