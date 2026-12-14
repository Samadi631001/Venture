using RiskManagement.Infrastructure.Persistence;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.VentureAnalysis;
using RiskManagement.Domain.VentureAnalysisAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class VentureAnalysisQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<VentureAnalysisListDto>>>,
      IQueryHandlerAsync<Result<VentureAnalysisDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<VentureAnalysisComboDto>>>
{
    private IQueryable<VentureAnalysis> Items => context.VentureAnalyses.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<VentureAnalysisListDto>>> Handle() =>
        Result<List<VentureAnalysisListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new VentureAnalysisListDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                VentureId = x.VentureId,
                CreationDate = x.CreationDate,
                VentureProbabilityId = x.VentureProbabilityId,
                IntensityId = x.IntensityId,
                CompatibilityId = x.CompatibilityId,
                ComplexityId = x.ComplexityId,
                UrgencyId = x.UrgencyId,
                DurationId = x.DurationId,
                ImpactId = x.ImpactId,
                VenturePeriodId = x.VenturePeriodId,
                ProcessStepId = x.ProcessStepId,
                ProcessPeriodId = x.ProcessPeriodId,
                SendType = x.SendType,
                ImpactScopeId = x.ImpactScopeId,
                DominoEffectId = x.DominoEffectId
            }).ToListAsync());

    public async Task<Result<VentureAnalysisDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new VentureAnalysisDetailDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                VentureId = x.VentureId,
                CreationDate = x.CreationDate,
                VentureProbabilityId = x.VentureProbabilityId,
                IntensityId = x.IntensityId,
                CompatibilityId = x.CompatibilityId,
                ComplexityId = x.ComplexityId,
                UrgencyId = x.UrgencyId,
                DurationId = x.DurationId,
                ImpactId = x.ImpactId,
                VenturePeriodId = x.VenturePeriodId,
                ProcessStepId = x.ProcessStepId,
                ProcessPeriodId = x.ProcessPeriodId,
                SendType = x.SendType,
                ImpactScopeId = x.ImpactScopeId,
                DominoEffectId = x.DominoEffectId
            }).SingleOrDefaultAsync();
        return dto == null ? Result<VentureAnalysisDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<VentureAnalysisDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<VentureAnalysisComboDto>>> IQueryHandlerAsync<Result<List<VentureAnalysisComboDto>>>.Handle() =>
        Result<List<VentureAnalysisComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new VentureAnalysisComboDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Title = x.Id.ToString()
            }).ToListAsync());
}
