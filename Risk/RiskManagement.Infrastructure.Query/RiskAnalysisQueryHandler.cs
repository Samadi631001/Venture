using RiskManagement.Infrastructure.Persistence;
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
    private IQueryable<RiskAnalysis> Items => context.RiskAnalyses.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<RiskAnalysisListDto>>> Handle() =>
        Result<List<RiskAnalysisListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new RiskAnalysisListDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                Date = x.Date,
                Number = x.Number,
                RiskRecordId = x.RiskRecordId,
                ConsequenceId = x.ConsequenceId,
                ProbabilityId = x.ProbabilityId,
                ApproachIds = x.ApproachIds,
                ProcessStepId = x.ProcessStepId,
                ProcessPeriodId = x.ProcessPeriodId
            }).ToListAsync());

    public async Task<Result<RiskAnalysisDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new RiskAnalysisDetailDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                Date = x.Date,
                Number = x.Number,
                RiskRecordId = x.RiskRecordId,
                ConsequenceId = x.ConsequenceId,
                ProbabilityId = x.ProbabilityId,
                ApproachIds = x.ApproachIds,
                ProcessStepId = x.ProcessStepId,
                ProcessPeriodId = x.ProcessPeriodId
            }).SingleOrDefaultAsync();
        return dto == null ? Result<RiskAnalysisDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<RiskAnalysisDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<RiskAnalysisComboDto>>> IQueryHandlerAsync<Result<List<RiskAnalysisComboDto>>>.Handle() =>
        Result<List<RiskAnalysisComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new RiskAnalysisComboDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Title = x.Id.ToString()
            }).ToListAsync());
}
