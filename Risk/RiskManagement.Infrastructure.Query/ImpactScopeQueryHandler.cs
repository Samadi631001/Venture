using RiskManagement.Infrastructure.Persistence;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.ImpactScope;
using RiskManagement.Domain.ImpactScopeAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class ImpactScopeQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<ImpactScopeListDto>>>,
      IQueryHandlerAsync<Result<ImpactScopeDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<ImpactScopeComboDto>>>
{
    private IQueryable<ImpactScope> Items => context.ImpactScopes.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<ImpactScopeListDto>>> Handle() =>
        Result<List<ImpactScopeListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new ImpactScopeListDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                Title = x.Title,
                Score = x.Score,
                VentureType = x.VentureType
            }).ToListAsync());

    public async Task<Result<ImpactScopeDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new ImpactScopeDetailDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                Title = x.Title,
                Score = x.Score,
                VentureType = x.VentureType
            }).SingleOrDefaultAsync();
        return dto == null ? Result<ImpactScopeDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<ImpactScopeDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<ImpactScopeComboDto>>> IQueryHandlerAsync<Result<List<ImpactScopeComboDto>>>.Handle() =>
        Result<List<ImpactScopeComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new ImpactScopeComboDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Title = x.Title ?? x.Id.ToString()
            }).ToListAsync());
}
