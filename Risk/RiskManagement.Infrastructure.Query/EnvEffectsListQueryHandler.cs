using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.EnvEffectsList;
using RiskManagement.Domain.EnvEffectsListAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class EnvEffectsListQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<EnvEffectsListListDto>>>,
      IQueryHandlerAsync<Result<EnvEffectsListDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<EnvEffectsListComboDto>>>
{
    private IQueryable<EnvEffectsList> Items => context.EnvEffectsListRows.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<EnvEffectsListListDto>>> Handle() =>
        Result<List<EnvEffectsListListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new EnvEffectsListListDto(x.Id, x.Guid, x.Revision, x.TableValueFkey, x.EnvFeatureAndEffectsDtlFkey, x.Type)).ToListAsync());

    public async Task<Result<EnvEffectsListDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new EnvEffectsListDetailDto(x.Id, x.Guid, x.Revision, x.TableValueFkey, x.EnvFeatureAndEffectsDtlFkey, x.Type)).SingleOrDefaultAsync();
        return dto == null ? Result<EnvEffectsListDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<EnvEffectsListDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<EnvEffectsListComboDto>>> IQueryHandlerAsync<Result<List<EnvEffectsListComboDto>>>.Handle() =>
        Result<List<EnvEffectsListComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new EnvEffectsListComboDto(x.Id, x.Guid, x.Id.ToString())).ToListAsync());
}
