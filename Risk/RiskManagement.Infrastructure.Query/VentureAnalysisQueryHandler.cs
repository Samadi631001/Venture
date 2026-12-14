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
    private IQueryable<VentureAnalysis> Items => context.VentureAnalysisRows.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<VentureAnalysisListDto>>> Handle() =>
        Result<List<VentureAnalysisListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new VentureAnalysisListDto(x.Id, x.Guid, x.Revision, x.VentureFkey, x.CreationDate, x.TblProbabilityFkey, x.IntensityFkey, x.CompatibilityFkey, x.ComplexityFkey, x.ImediacyFkey, x.DuranceFkey, x.ImpactFkey, x.VenturePeriodFkey, x.FlwProcessBoxFkey, x.ProcessDorehHdrFkey, x.TypeSend, x.AffectDomainId, x.DominoAffectId)).ToListAsync());

    public async Task<Result<VentureAnalysisDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new VentureAnalysisDetailDto(x.Id, x.Guid, x.Revision, x.VentureFkey, x.CreationDate, x.TblProbabilityFkey, x.IntensityFkey, x.CompatibilityFkey, x.ComplexityFkey, x.ImediacyFkey, x.DuranceFkey, x.ImpactFkey, x.VenturePeriodFkey, x.FlwProcessBoxFkey, x.ProcessDorehHdrFkey, x.TypeSend, x.AffectDomainId, x.DominoAffectId)).SingleOrDefaultAsync();
        return dto == null ? Result<VentureAnalysisDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<VentureAnalysisDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<VentureAnalysisComboDto>>> IQueryHandlerAsync<Result<List<VentureAnalysisComboDto>>>.Handle() =>
        Result<List<VentureAnalysisComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new VentureAnalysisComboDto(x.Id, x.Guid, x.Id.ToString())).ToListAsync());
}
