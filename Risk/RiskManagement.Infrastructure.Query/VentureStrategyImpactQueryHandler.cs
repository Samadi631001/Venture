using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.VentureStrategyImpact;
using RiskManagement.Domain.VentureStrategyImpactAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class VentureStrategyImpactQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<VentureStrategyImpactListDto>>>,
      IQueryHandlerAsync<Result<VentureStrategyImpactDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<VentureStrategyImpactComboDto>>>
{
    private IQueryable<VentureStrategyImpact> Items => context.VentureStrategyImpactRows.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<VentureStrategyImpactListDto>>> Handle() =>
        Result<List<VentureStrategyImpactListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new VentureStrategyImpactListDto(x.Id, x.Guid, x.Revision, x.VentureId, x.StrategyId, x.ImpactItemId)).ToListAsync());

    public async Task<Result<VentureStrategyImpactDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new VentureStrategyImpactDetailDto(x.Id, x.Guid, x.Revision, x.VentureId, x.StrategyId, x.ImpactItemId)).SingleOrDefaultAsync();
        return dto == null ? Result<VentureStrategyImpactDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<VentureStrategyImpactDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<VentureStrategyImpactComboDto>>> IQueryHandlerAsync<Result<List<VentureStrategyImpactComboDto>>>.Handle() =>
        Result<List<VentureStrategyImpactComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new VentureStrategyImpactComboDto(x.Id, x.Guid, x.Id.ToString())).ToListAsync());
}
