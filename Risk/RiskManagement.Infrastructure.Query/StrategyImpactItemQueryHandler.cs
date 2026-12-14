using RiskManagement.Infrastructure.Persistence;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.StrategyImpactItem;
using RiskManagement.Domain.StrategyImpactItemAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class StrategyImpactItemQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<StrategyImpactItemListDto>>>,
      IQueryHandlerAsync<Result<StrategyImpactItemDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<StrategyImpactItemComboDto>>>
{
    private IQueryable<StrategyImpactItem> Items => context.StrategyImpactItems.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<StrategyImpactItemListDto>>> Handle() =>
        Result<List<StrategyImpactItemListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new StrategyImpactItemListDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                Title = x.Title,
                Score = x.Score
            }).ToListAsync());

    public async Task<Result<StrategyImpactItemDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new StrategyImpactItemDetailDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                Title = x.Title,
                Score = x.Score
            }).SingleOrDefaultAsync();
        return dto == null ? Result<StrategyImpactItemDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<StrategyImpactItemDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<StrategyImpactItemComboDto>>> IQueryHandlerAsync<Result<List<StrategyImpactItemComboDto>>>.Handle() =>
        Result<List<StrategyImpactItemComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new StrategyImpactItemComboDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Title = x.Title ?? x.Id.ToString()
            }).ToListAsync());
}
