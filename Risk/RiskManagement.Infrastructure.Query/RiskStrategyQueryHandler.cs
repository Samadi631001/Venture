using RiskManagement.Infrastructure.Persistence;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.RiskStrategy;
using RiskManagement.Domain.RiskStrategyAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class RiskStrategyQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<RiskStrategyListDto>>>,
      IQueryHandlerAsync<Result<RiskStrategyDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<RiskStrategyComboDto>>>
{
    private IQueryable<RiskStrategy> Items => context.RiskStrategies.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<RiskStrategyListDto>>> Handle() =>
        Result<List<RiskStrategyListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new RiskStrategyListDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                LatinName = x.LatinName,
                Title = x.Title,
                QSPMScore = x.QSPMScore
            }).ToListAsync());

    public async Task<Result<RiskStrategyDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new RiskStrategyDetailDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                LatinName = x.LatinName,
                Title = x.Title,
                QSPMScore = x.QSPMScore
            }).SingleOrDefaultAsync();
        return dto == null ? Result<RiskStrategyDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<RiskStrategyDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<RiskStrategyComboDto>>> IQueryHandlerAsync<Result<List<RiskStrategyComboDto>>>.Handle() =>
        Result<List<RiskStrategyComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new RiskStrategyComboDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Title = x.Title ?? x.Id.ToString()
            }).ToListAsync());
}
