using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.Strategy;
using RiskManagement.Domain.StrategyAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class StrategyQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<StrategyListDto>>>,
      IQueryHandlerAsync<Result<StrategyDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<StrategyComboDto>>>
{
    private IQueryable<Strategy> Items => context.StrategyRows.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<StrategyListDto>>> Handle() =>
        Result<List<StrategyListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new StrategyListDto(x.Id, x.Guid, x.Revision, x.LatinName, x.Title, x.QSPMScore)).ToListAsync());

    public async Task<Result<StrategyDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new StrategyDetailDto(x.Id, x.Guid, x.Revision, x.LatinName, x.Title, x.QSPMScore)).SingleOrDefaultAsync();
        return dto == null ? Result<StrategyDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<StrategyDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<StrategyComboDto>>> IQueryHandlerAsync<Result<List<StrategyComboDto>>>.Handle() =>
        Result<List<StrategyComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new StrategyComboDto(x.Id, x.Guid, x.Title ?? x.Id.ToString())).ToListAsync());
}
