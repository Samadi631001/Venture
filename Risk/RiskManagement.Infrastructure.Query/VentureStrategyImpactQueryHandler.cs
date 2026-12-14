using RiskManagement.Infrastructure.Persistence;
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
    private IQueryable<VentureStrategyImpact> Items => context.VentureStrategyImpacts.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<VentureStrategyImpactListDto>>> Handle() =>
        Result<List<VentureStrategyImpactListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new VentureStrategyImpactListDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                VentureId = x.VentureId,
                RiskStrategyId = x.RiskStrategyId,
                StrategyImpactItemId = x.StrategyImpactItemId
            }).ToListAsync());

    public async Task<Result<VentureStrategyImpactDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new VentureStrategyImpactDetailDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                VentureId = x.VentureId,
                RiskStrategyId = x.RiskStrategyId,
                StrategyImpactItemId = x.StrategyImpactItemId
            }).SingleOrDefaultAsync();
        return dto == null ? Result<VentureStrategyImpactDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<VentureStrategyImpactDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<VentureStrategyImpactComboDto>>> IQueryHandlerAsync<Result<List<VentureStrategyImpactComboDto>>>.Handle() =>
        Result<List<VentureStrategyImpactComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new VentureStrategyImpactComboDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Title = x.Id.ToString()
            }).ToListAsync());
}
