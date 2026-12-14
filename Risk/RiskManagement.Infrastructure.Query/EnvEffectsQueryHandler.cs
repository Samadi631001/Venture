using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.EnvEffects;
using RiskManagement.Domain.EnvEffectsAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class EnvEffectsQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<EnvEffectsListDto>>>,
      IQueryHandlerAsync<Result<EnvEffectsDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<EnvEffectsComboDto>>>
{
    private IQueryable<EnvEffects> Items => context.EnvEffectsRows.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<EnvEffectsListDto>>> Handle() =>
        Result<List<EnvEffectsListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new EnvEffectsListDto(x.Id, x.Guid, x.Revision, x.Desc, x.Ptype)).ToListAsync());

    public async Task<Result<EnvEffectsDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new EnvEffectsDetailDto(x.Id, x.Guid, x.Revision, x.Desc, x.Ptype)).SingleOrDefaultAsync();
        return dto == null ? Result<EnvEffectsDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<EnvEffectsDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<EnvEffectsComboDto>>> IQueryHandlerAsync<Result<List<EnvEffectsComboDto>>>.Handle() =>
        Result<List<EnvEffectsComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new EnvEffectsComboDto(x.Id, x.Guid, x.Desc ?? x.Id.ToString())).ToListAsync());
}
